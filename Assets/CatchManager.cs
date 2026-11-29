using UnityEngine;

public class CatchManager : MonoBehaviour
{
    public ScoreManager scoreManager;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("碰到了：" + other.name);

        if (other.CompareTag("Apple"))
        {
            Debug.Log("接到蘋果！");
            scoreManager.AddScore(10);
            Destroy(other.gameObject);
        }

        if (other.CompareTag("Bomb"))
        {
            Debug.Log("碰到炸彈！");
            scoreManager.AddScore(-20);
            Destroy(other.gameObject);
        }
    }
}