using UnityEngine;

public class PlayerEvolution : MonoBehaviour
{
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        int score = GameManager.Instance.score;

        Debug.Log("현재 게임 점수: " + score);

        if (score >= 600)
        {
            animator.SetInteger("Level", 3);
            Debug.Log("Level 3");
        }
        else if (score >= 400)
        {
            animator.SetInteger("Level", 2);
            Debug.Log("Level 2");
        }
        else if (score >= 200)
        {
            animator.SetInteger("Level", 1);
            Debug.Log("Level 1");
        }
        else
        {
            animator.SetInteger("Level", 0);
            Debug.Log("Level 0");
        }
    }
}