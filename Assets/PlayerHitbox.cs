using UnityEngine;

public class PlayerHitbox : MonoBehaviour
{
    public int playerScore = 0;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("EnemyBall"))
        {
            ScoreManager.Instance.AddSkeletonScore(1);
        }
    }
}
