using UnityEngine;

public class Catcher : MonoBehaviour
{
    public float Mult = 1f;
    [SerializeField] JackpotPopup jackpot;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    void OnTriggerEnter2D(Collider2D stuf)
    {
        if (stuf.attachedRigidbody == null) return;

        Ball boool = stuf.GetComponentInParent<Ball>();
        if (boool == null || boool.Data == null) return;

        pay(boool); 
        Destroy(stuf.attachedRigidbody.gameObject);
    }


    public void pay(Ball boool)
    {
        if (boool == null || boool.Data == null) return;

        int payout = Mathf.RoundToInt(boool.Data.value * Mult);

        CurrencyManager.Instance.Add(payout);
        if (jackpot != null) jackpot.Show(payout);
    
    }
}
