using TMPro;
using UnityEngine;

public class Catcher : MonoBehaviour
{
    public float Mult = 1f;
    [SerializeField] JackpotPopup jackpot;
    [SerializeField] TMP_Text Tmult;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (Tmult != null) Tmult.text = Mult + "x";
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

        double payout = boool.Value * Mult;

        CurrencyManager.Instance.Add(payout);
        if (jackpot != null) jackpot.Show(payout);

    }
}

