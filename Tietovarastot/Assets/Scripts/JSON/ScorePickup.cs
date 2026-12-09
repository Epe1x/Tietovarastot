using UnityEngine;

// Kerättävä objekti, josta saa pisteitä
public class ScorePickup : MonoBehaviour
{
    [SerializeField] private int scoreValue = 5;
    [SerializeField] private float rotateSpeed = 90f;

    private void Update()
    {
        transform.Rotate(0f, rotateSpeed * Time.deltaTime, 0f, Space.World);
    }

    private void OnTriggerEnter(Collider other)
    {
        Player player = other.GetComponent<Player>();

        if (player != null)
        {
            player.AddScore(scoreValue);
            Destroy(gameObject);
        }
    }
}
