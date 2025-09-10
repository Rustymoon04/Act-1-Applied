using UnityEngine;
using UnityEngine.SceneManagement;

public class NoGoZone : MonoBehaviour
{
    public Transform player;
    public float dangerRadius = 3f;
    public float failRadius = 1f;
    public GameObject warningUI;

    private Vector3 originalPos;
    private SpriteRenderer sr;

    void Start()
    {
        originalPos = transform.position;
        sr = GetComponent<SpriteRenderer>();
        if (warningUI != null) warningUI.SetActive(false);
    }

    void Update()
    {
        float dist = GetDistance(player.position, transform.position);

        if (dist < failRadius)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        else if (dist < dangerRadius)
        {
            sr.color = Color.red;
            transform.position = originalPos + new Vector3(
                Mathf.Sin(Time.time * 20f) * 0.1f,
                Mathf.Cos(Time.time * 20f) * 0.1f,
                0f
            );

            if (warningUI != null) warningUI.SetActive(true);
        }
        else
        {
            sr.color = Color.white;
            transform.position = originalPos;
            if (warningUI != null) warningUI.SetActive(false);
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
