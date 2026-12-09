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

        Ball ball = other.GetComponentInParent<Ball>();
        if (ball == null || ball.Data == null) return;

        int payout = Mathf.RoundToInt(ball.Data.value * Mult);

        CurrencyManager.Instance.Add(payout);
        Debug.Log("Bola masuk " + Mult + "x | value " + ball.Data.value + " | +" + payout);
        Destroy(other.attachedRigidbody.gameObject);
    }
}
