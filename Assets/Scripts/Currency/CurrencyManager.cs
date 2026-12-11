using System;
using UnityEngine;

public class CurrencyManager : MonoBehaviour
{
    public static CurrencyManager Instance { get; private set; }

    [SerializeField] float startingCoins = 500f;

    const string SaveKey = "coins";

    public float Coins { get; private set; }
    public event Action<float> OnChanged;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        Coins = PlayerPrefs.GetFloat(SaveKey, startingCoins);
    }

    void Start()
    {
        OnChanged?.Invoke(Coins);
    }

    public void Add(float amount)
    {
        if (amount <= 0f) return;
        Coins += amount;
        Commit();
    }

    public bool TrySpend(float amount)
    {
        if (amount < 0f || Coins < amount) return false;
        Coins -= amount;
        Commit();
        return true;
    }

    void Commit()
    {
        PlayerPrefs.SetFloat(SaveKey, Coins);
        PlayerPrefs.Save();
        OnChanged?.Invoke(Coins);
    }

    public void Resetcoins()
    {
        Coins = startingCoins;
        Commit();
    }
}