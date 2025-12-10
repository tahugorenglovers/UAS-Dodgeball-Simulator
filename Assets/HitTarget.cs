using UnityEngine;

public class HitTarget : MonoBehaviour
{
    public int score = 0;

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Dodgeball"))
        {
            score++;
            Debug.Log("SKELETON HIT! Score = " + score);
        }
    }
}
