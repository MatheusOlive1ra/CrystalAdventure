
using UnityEngine;

public class Collectible : MonoBehaviour
{
    public int points = 10;

    private bool collected = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !collected)
        {
            collected = true;

            GameManager.Instance.CollectCrystal(points);

            Destroy(gameObject);
        }
    }
}
