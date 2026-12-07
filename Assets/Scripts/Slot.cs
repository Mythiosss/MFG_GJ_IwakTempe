using UnityEngine;

public class Catcher : MonoBehaviour
{
    public float Mult = 1f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }   
    void OnTriggerEnter2D(Collider2D other)
    {

        if (other.attachedRigidbody == null) return;

        Debug.Log("Bola masuk " + Mult + "x");  
        Destroy(other.gameObject);
    }
}
