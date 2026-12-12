using UnityEngine;

public class BallSpawner : MonoBehaviour
{
    public float randomX = 0.2f;
    public float Xmin = 0.03f;
    public GameObject bola;

    public void Spawnbola(BallData data)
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
            ball.Initialize(data);
        }
        BallPath path = obj.GetComponent<BallPath>();
        if (path != null && Upgrademanager.Instance != null)
        {
            path.Speed = Upgrademanager.Instance.Dropspeedmult; 
        }
    }

}