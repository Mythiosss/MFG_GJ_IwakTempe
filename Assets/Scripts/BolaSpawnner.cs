using UnityEngine;

public class BallSpawner : MonoBehaviour
{
    public float randomX = 0.2f;
    public float Xmin = 0.03f;
    public GameObject bola;
    // seconds a ball takes to fall on the day 1, 2 and 3 machines
    public float[] fallSeconds = { 3.12f, 3.45f, 3.75f };

    public void Spawnbola(BallData data, double value, float delay = 0f)
    { 
        SaveSystem.Data.ballsRolled++; // written to disk with the coins that paid for it
        float offset = Random.Range(Xmin, randomX);
        if (Random.value < 0.5f)
        { 
            offset = -offset; 
        }
        float x = transform.position.x + offset;
        Vector3 pos = new Vector3(x, transform.position.y, 0f);
        GameObject obj = Instantiate(bola, pos, Quaternion.identity);

        Ball ball = obj.GetComponent<Ball>();
        if (ball != null)
        {
            ball.Initialize(data, value);
        }
        BallPath path = obj.GetComponent<BallPath>();
        if (path != null)
        {
            path.fallTime = fallSeconds[Mathf.Clamp(SaveSystem.Data.day - 1, 0, fallSeconds.Length - 1)];
            path.delay = delay;
            if (Upgrademanager.Instance != null) path.Speed = Upgrademanager.Instance.Dropspeedmult;
        }
    }

}