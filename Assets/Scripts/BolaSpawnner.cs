using UnityEditor.Build.Content;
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
        float x = transform.position.x + Random.Range(-randomX, randomX);
        Vector3 pos = new Vector3(x, transform.position.y, 0);
        Instantiate(bola, pos, Quaternion.identity);
    }


}
