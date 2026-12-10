using System;
using UnityEngine;

public class CurrencyManager : MonoBehaviour
{
    public static CurrencyManager Instance { get; private set; }

    [SerializeField] int startingCoins = 500;

    const string SaveKey = "coins";

    public int Coins { get; private set; }
    public event Action<int> OnChanged;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        Coins = PlayerPrefs.GetInt(SaveKey, startingCoins);
    }

    void Start()
    {
        OnChanged?.Invoke(Coins);
    }

    public void Add(int amount)
    {
        if (amount <= 0) return;
        Coins += amount;
        Commit();
    }

    public bool TrySpend(int amount)
    {
        if (amount < 0 || Coins < amount) return false;
        Coins -= amount;
        Commit();
        return true;
    }

    void Commit()
    {
        PlayerPrefs.SetInt(SaveKey, Coins);
        PlayerPrefs.Save();
        OnChanged?.Invoke(Coins);
    }
    public void Resetcoins()
    {
        Coins = startingCoins;
        Commit();
    }
}