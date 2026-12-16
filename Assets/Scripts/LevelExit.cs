using UnityEngine;

public class LevelExit : MonoBehaviour
{
    public string nextScene;
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) GameManager.Instance.Finish(nextScene);
    }
}
