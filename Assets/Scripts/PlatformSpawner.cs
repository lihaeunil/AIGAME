using UnityEngine;

public class MapGenerator : MonoBehaviour
{
    [Header("필수 연결")]
    public GameObject platformPrefab;
    public Transform player;
    public Transform startPlatform;

    [Header("오뎅 생성")]
    public GameObject odengPrefab;
    public Transform odengStartPoint;
    public float odengYOffsetFromPlatform = 0.65f;

    [Header("문어 친구 생성")]
    public GameObject octopusFriendPrefab;
    public float octopusYOffsetFromPlatform = 2.0f;
    public float octopusXOffset = 0f;

    [Header("문어 친구 랜덤 생성")]
    public bool canSpawnOctopus = true;

    [Range(0f, 1f)]
    public float octopusSpawnChance = 0.15f;

    [Header("장애물 랜덤 생성")]
    public GameObject[] obstaclePrefabs;
    public Transform obstacleStartPoint;

    [Range(0f, 1f)]
    public float obstacleSpawnChance = 0.2f;

    public float obstacleYOffset = 0.8f;

    [Header("장애물 생성 제한")]
    public float minPlatformLengthForObstacle = 4f;
    public float obstacleSafeMargin = 1.2f;

    [Header("장애물 근처 오뎅 제거 범위")]
    public float obstacleOdengClearWidth = 2f;
    public float obstacleOdengClearHeight = 2f;

    [Header("카메라 기준 높이 제한")]
    public Camera mainCamera;

    [Range(0.1f, 0.9f)]
    public float maxScreenHeightRatio = 0.5f;

    public float topMargin = 0.3f;

    [Header("생성 거리")]
    public float spawnAheadDistance = 25f;

    [Header("첫 발판 이후 간격")]
    public float firstGap = 5f;

    [Header("발판 간격")]
    public float minGap = 1.5f;
    public float maxGap = 5f;

    [Header("발판 길이")]
    public float veryShortLength = 2f;
    public float shortLength = 3.2f;
    public float normalLength = 5.2f;
    public float longLength = 8.5f;

    [Header("발판 높이 범위")]
    public float minY = -3.4f;
    public float maxY = -1.2f;

    [Header("높이 변화")]
    public float smallYChange = 0.35f;
    public float bigYChange = 1.0f;
    public float extremeYChange = 1.4f;

    private float lastRightX;
    private float lastY;
    private bool firstPlatformGenerated = false;
    private int platformCount = 0;
    private bool startOdengSpawned = false;

    private float savedOdengX;
    private float savedOdengY;
    private float savedOdengWidth = 0.8f;
    private Vector3 savedOdengScale = Vector3.one;
    private bool savedOdengInfo = false;

    private float savedObstacleYOffset;
    private bool savedObstacleInfo = false;

    void Start()
    {
        if (player == null || platformPrefab == null)
        {
            Debug.LogWarning("Player 또는 Platform Prefab이 연결되지 않았습니다.");
            return;
        }

        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        SaveOdengStartInfo();
        SaveObstacleStartInfo();

        if (startPlatform != null)
        {
            Collider2D startCol = startPlatform.GetComponent<Collider2D>();

            if (startCol != null)
                lastRightX = startCol.bounds.max.x;
            else
                lastRightX = startPlatform.position.x + 8f;

            lastY = startPlatform.position.y;
        }
        else
        {
            lastRightX = player.position.x + 8f;
            lastY = player.position.y - 1.5f;
        }

        lastY = ClampYByScreen(lastY);

        SpawnStartOdengLine();
    }

    void Update()
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsGameRunning)
            return;

        if (player == null || platformPrefab == null) return;

        if (player.position.x + spawnAheadDistance > lastRightX)
        {
            SpawnPlatform();
        }
    }

    void SaveOdengStartInfo()
    {
        if (odengStartPoint == null) return;

        savedOdengX = odengStartPoint.position.x;
        savedOdengY = odengStartPoint.position.y;
        savedOdengScale = odengStartPoint.localScale;

        SpriteRenderer sr = odengStartPoint.GetComponent<SpriteRenderer>();

        if (sr != null)
        {
            savedOdengWidth = sr.bounds.size.x;
        }

        savedOdengInfo = true;
    }

    void SaveObstacleStartInfo()
    {
        if (obstacleStartPoint == null || startPlatform == null)
        {
            savedObstacleInfo = false;
            return;
        }

        savedObstacleYOffset = obstacleStartPoint.position.y - startPlatform.position.y;
        savedObstacleInfo = true;
    }

    void SpawnStartOdengLine()
    {
        if (startOdengSpawned) return;
        if (odengPrefab == null || startPlatform == null || !savedOdengInfo) return;

        OdengItem odengItem = odengPrefab.GetComponent<OdengItem>();

        if (odengItem == null)
        {
            Debug.LogWarning("Odeng Prefab에 OdengItem 스크립트가 없습니다.");
            return;
        }

        odengItem.SpawnOnStartPlatform(
            odengPrefab,
            savedOdengX,
            savedOdengY,
            savedOdengWidth,
            savedOdengScale,
            lastRightX
        );

        startOdengSpawned = true;
    }

    void SpawnPlatform()
    {
        platformCount++;

        float length = GetPlatformLength();
        float gap = GetGap();
        float newY = GetNextY();

        float halfLength = length / 2f;
        float newX = lastRightX + gap + halfLength;

        GameObject platform = Instantiate(platformPrefab);

        platform.transform.localScale = new Vector3(
            length,
            platform.transform.localScale.y,
            platform.transform.localScale.z
        );

        platform.transform.position = new Vector3(newX, newY, 0f);

        SpawnOdengLineOnGeneratedPlatform(newX, newY, length);

        TrySpawnObstacleRandomly(newX, newY, length);

        TrySpawnOctopusFriendRandomly(newX, newY, length);

        lastRightX = newX + halfLength;
        lastY = newY;
    }

    void SpawnOdengLineOnGeneratedPlatform(float platformCenterX, float platformY, float platformLength)
    {
        if (odengPrefab == null || !savedOdengInfo) return;

        OdengItem odengItem = odengPrefab.GetComponent<OdengItem>();

        if (odengItem == null)
        {
            Debug.LogWarning("Odeng Prefab에 OdengItem 스크립트가 없습니다.");
            return;
        }

        odengItem.SpawnOnGeneratedPlatform(
            odengPrefab,
            platformCenterX,
            platformY,
            platformLength,
            odengYOffsetFromPlatform,
            savedOdengWidth,
            savedOdengScale
        );
    }

    void TrySpawnOctopusFriendRandomly(float platformCenterX, float platformY, float platformLength)
    {
        if (octopusFriendPrefab == null) return;
        if (!canSpawnOctopus) return;
        if (Random.value > octopusSpawnChance) return;

        float spawnX = platformCenterX + octopusXOffset;
        float spawnY = platformY + octopusYOffsetFromPlatform;

        Instantiate(
            octopusFriendPrefab,
            new Vector3(spawnX, spawnY, 0f),
            Quaternion.identity
        );
    }

    GameObject TrySpawnObstacleRandomly(float platformCenterX, float platformY, float platformLength)
    {
        if (obstaclePrefabs == null || obstaclePrefabs.Length == 0) return null;

        if (platformLength < minPlatformLengthForObstacle) return null;

        if (Random.value > obstacleSpawnChance) return null;

        GameObject selectedObstacle = obstaclePrefabs[
            Random.Range(0, obstaclePrefabs.Length)
        ];

        float minX = platformCenterX - platformLength / 2f + obstacleSafeMargin;
        float maxX = platformCenterX + platformLength / 2f - obstacleSafeMargin;

        if (minX >= maxX) return null;

        float randomX = Random.Range(minX, maxX);

        float yOffset = savedObstacleInfo ? savedObstacleYOffset : obstacleYOffset;
        float spawnY = platformY + yOffset;

        GameObject obstacle = Instantiate(
            selectedObstacle,
            new Vector3(randomX, spawnY, 0f),
            Quaternion.identity
        );

        ClearOdengNearObstacle(obstacle.transform.position);

        return obstacle;
    }

    void ClearOdengNearObstacle(Vector3 obstaclePosition)
    {
        GameObject[] allObjects = GameObject.FindObjectsByType<GameObject>(FindObjectsSortMode.None);

        foreach (GameObject obj in allObjects)
        {
            if (obj.name.Contains("Odeng"))
            {
                float xDistance = Mathf.Abs(obj.transform.position.x - obstaclePosition.x);
                float yDistance = Mathf.Abs(obj.transform.position.y - obstaclePosition.y);

                if (xDistance < obstacleOdengClearWidth && yDistance < obstacleOdengClearHeight)
                {
                    Destroy(obj);
                }
            }
        }
    }

    float GetPlatformLength()
    {
        int pattern = Random.Range(0, 100);

        if (pattern < 20)
            return Random.Range(veryShortLength, veryShortLength + 0.8f);
        else if (pattern < 50)
            return Random.Range(shortLength, shortLength + 1.2f);
        else if (pattern < 80)
            return Random.Range(normalLength, normalLength + 1.5f);
        else
            return Random.Range(longLength, longLength + 2f);
    }

    float GetGap()
    {
        if (!firstPlatformGenerated)
        {
            firstPlatformGenerated = true;
            return firstGap;
        }

        int pattern = Random.Range(0, 100);

        if (pattern < 30)
            return Random.Range(minGap, minGap + 0.8f);
        else if (pattern < 70)
            return Random.Range(2.4f, 3.8f);
        else
            return Random.Range(4f, maxGap);
    }

    float GetNextY()
    {
        float newY;
        int pattern = Random.Range(0, 100);

        float screenLimitedMaxY = GetScreenLimitedMaxY();

        if (lastY > screenLimitedMaxY - 0.3f)
        {
            newY = lastY - Random.Range(0.8f, bigYChange);
        }
        else if (lastY < minY + 0.3f)
        {
            newY = lastY + Random.Range(0.8f, bigYChange);
        }
        else
        {
            if (pattern < 25)
                newY = lastY + Random.Range(bigYChange, extremeYChange);
            else if (pattern < 50)
                newY = lastY - Random.Range(bigYChange, extremeYChange);
            else if (pattern < 85)
                newY = lastY + Random.Range(-smallYChange, smallYChange);
            else
                newY = Random.Range(minY, screenLimitedMaxY);
        }

        return ClampYByScreen(newY);
    }

    float GetScreenLimitedMaxY()
    {
        if (mainCamera == null)
        {
            return maxY;
        }

        float zDistance = 0f - mainCamera.transform.position.z;

        Vector3 screenLimitPos = mainCamera.ViewportToWorldPoint(
            new Vector3(0.5f, maxScreenHeightRatio, zDistance)
        );

        return Mathf.Min(maxY, screenLimitPos.y - topMargin);
    }

    float ClampYByScreen(float y)
    {
        float screenLimitedMaxY = GetScreenLimitedMaxY();
        return Mathf.Clamp(y, minY, screenLimitedMaxY);
    }
}