using UnityEngine;
using UnityEngine.InputSystem;

public class BallSpawner : MonoBehaviour
{
    public float randomX = 0.2f;

    public GameObject bola;

    void Start()
    {

    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Spawnbola();
        }
    }

    public void Spawnbola()
    {
        var inv = InventoryManager.Instance;
        BallData data = inv.Selected;
        if (data == null || !inv.TryConsume(data)) return;

        float x = transform.position.x + Random.Range(-randomX, randomX);
        Vector3 pos = new Vector3(x, transform.position.y, 0);
        GameObject obj = Instantiate(bola, pos, Quaternion.identity);

        Ball ball = obj.GetComponent<Ball>();
        if (ball != null) ball.Initialize(data);
    }


}
