using UnityEngine;

public class BallSpawner : MonoBehaviour
{
    public float randomX = 0.2f;
    public GameObject bola;

    public void Spawnbola(BallData data)
    {
        float x = transform.position.x + Random.Range(-randomX, randomX);
        Vector3 pos = new Vector3(x, transform.position.y, 0f);
        GameObject obj = Instantiate(bola, pos, Quaternion.identity);

        Ball ball = obj.GetComponent<Ball>();
        if (ball != null) ball.Initialize(data);

        Rigidbody2D rb = obj.GetComponentInChildren<Rigidbody2D>();
        if (rb != null && Upgrademanager.Instance != null)
        {

            rb.gravityScale *= Upgrademanager.Instance.Dropspeedmult;
        }
    }

}