using UnityEngine;

public class Catcher : MonoBehaviour
{
    public float Mult = 1f;
    public int baseValue = 10;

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
        float ballMult = ball != null && ball.Data != null ? ball.Data.multiplier : 1f;
        int payout = Mathf.RoundToInt(baseValue * Mult * ballMult);

        CurrencyManager.Instance.Add(payout);
        Debug.Log("Bola masuk " + Mult + "x | bola x" + ballMult + " | +" + payout);
        Destroy(other.attachedRigidbody.gameObject);
    }
}
