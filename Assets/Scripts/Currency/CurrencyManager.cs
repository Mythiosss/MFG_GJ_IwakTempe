using System;
using UnityEngine;

public class CurrencyManager : MonoBehaviour
{
    public static CurrencyManager Instance { get; private set; }

    [SerializeField] double startingCoins = 0;
    [SerializeField] float saveInterval = 1f;

    bool dirty;
    float saveTimer;

    public double Coins { get; private set; }
    public event Action<double> OnChanged;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        double saved = SaveSystem.Data.coins;
        Coins = saved >= 0f ? saved : startingCoins;
    }

    void Start()
    {
        OnChanged?.Invoke(Coins);
    }

    void Update()
    {
        if (!dirty) return;

        saveTimer += Time.unscaledDeltaTime;
        if (saveTimer >= saveInterval) Flush();
    }

    void OnApplicationPause(bool pause)
    {
        if (pause) Flush();
    }

    void OnApplicationQuit()
    {
        Flush();
    }

    void OnDestroy()
    {
        if (Instance == this) Flush();
    }

    public void Add(double amount)
    {
        if (amount <= 0f) return;
        Coins = Math.Round(Coins + amount, 2); // cents, so an exact price is never a hair short
        Commit();
    }

    public bool TrySpend(double amount)
    {
        if (amount < 0f || Coins < amount) return false;
        Coins = Math.Round(Coins - amount, 2);
        Commit();
        return true;
    }

    void Commit()
    {
        SaveSystem.Data.coins = Coins;
        dirty = true;
        OnChanged?.Invoke(Coins);
    }

    void Flush()
    {
        if (!dirty) return;
        SaveSystem.Write();
        dirty = false;
        saveTimer = 0f;
    }

    public void Resetcoins()
    {
        Coins = startingCoins;
        Commit();
    }
}