using UnityEngine;

public class FinishZone : MonoBehaviour
{
    public Transform player;
    public float winRadius = 1.5f;
    public GameObject winUI;

    void Start()
    {
        if (winUI != null) winUI.SetActive(false);
    }

    void Update()
    {
        float dist = GetDistance(player.position, transform.position);

        if (dist < winRadius)
        {
            if (winUI != null) winUI.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    
    float GetDistance(Vector3 a, Vector3 b)
    {
        return Mathf.Sqrt(
            Mathf.Pow(a.x - b.x, 2) +
            Mathf.Pow(a.y - b.y, 2)
        );
    }
}
