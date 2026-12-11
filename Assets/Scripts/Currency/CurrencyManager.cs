using System;
using UnityEngine;

public class CurrencyManager : MonoBehaviour
{
    public static CurrencyManager Instance { get; private set; }

    [SerializeField] float startingCoins = 500f;
    [SerializeField] float saveInterval = 1f;

    bool dirty;
    float saveTimer;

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

        float saved = SaveSystem.Data.coins;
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