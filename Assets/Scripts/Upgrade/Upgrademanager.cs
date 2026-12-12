using System;
using UnityEngine;

public enum Upgradetipe { AutoDrop, DropSpeed, Rollsperclick, BuySpeed }

public class Upgrademanager : MonoBehaviour
{
    public static Upgrademanager Instance { get; private set; }

    [SerializeField] private int Maxlvl = 10; // extra levels unlocked each day
    [SerializeField] private float Costgrowth = 1.32f;
    // price multiplier for the levels unlocked on day 1, 2 and 3
    [SerializeField] private float[] Daycostmult = { 4f, 40f, 1500f };

    public int PAutodrop;
    public int Pdropspeed;
    public int PRollperclick;
    public int PBuyspeed;
    public bool Autoon = true;

    [SerializeField] private float Dropspeedperlevel;
    [SerializeField] private float Baseautorate;
    [SerializeField] private float Buyspeedgrowth = 1.118f;
    [SerializeField] private int Levelsperextraroll;

    public event Action Onchanged;
    public bool Autorunning => Autodrop && Autoon;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        Autoon = SaveSystem.Data.autoOn;
    }

    public int Getlevel(Upgradetipe type) => SaveSystem.Data.GetUpgrade((int)type);

    public int Getmaxlvl(Upgradetipe type) =>
        type == Upgradetipe.AutoDrop ? 1 : Maxlvl * Mathf.Clamp(SaveSystem.Data.day, 1, Daycostmult.Length);

    public bool Autodrop => Getlevel(Upgradetipe.AutoDrop) > 0;

    public bool Ismax(Upgradetipe type) => Getlevel(type) >= Getmaxlvl(type);

    public double Getcost(Upgradetipe type)
    {
        if (type == Upgradetipe.AutoDrop)
        {
            return PAutodrop;
        }
        int basePrice = type == Upgradetipe.DropSpeed ? Pdropspeed
            : type == Upgradetipe.Rollsperclick ? PRollperclick
            : PBuyspeed;
        int level = Getlevel(type); // the level being bought is level + 1
        float daymult = Daycostmult[Mathf.Min(level / Maxlvl, Daycostmult.Length - 1)];
        return Math.Round(basePrice * Math.Pow(Costgrowth, level) * daymult);
    }

    public bool Buyable(Upgradetipe type)
    {
        if (Ismax(type)) return false;
        if (type == Upgradetipe.BuySpeed && !Autodrop) return false;
        return true;
    }

    public bool Buy(Upgradetipe type)
    {
        /*if (Daymanager.Paus)
        {
            return;
        }*/
        if (Daymanager.Paus) return false;

        if (!Buyable(type)) return false;
        if (!CurrencyManager.Instance.TrySpend(Getcost(type))) return false;

        SaveSystem.Data.SetUpgrade((int)type, Getlevel(type) + 1);
        SaveSystem.Write();
        Onchanged?.Invoke();
        return true;
    }

    public float Dropspeedmult => Dropspeeat(Getlevel(Upgradetipe.DropSpeed));
    public int Rollsperclick => Rollsat(Getlevel(Upgradetipe.Rollsperclick));
    public float Autorate => Rateat(Getlevel(Upgradetipe.BuySpeed));

    float Dropspeeat(int level) => 1f + Dropspeedperlevel * level;
    int Rollsat(int level) => 1 + level / Levelsperextraroll;
    float Rateat(int Boughtlevel) => Baseautorate * Mathf.Pow(Buyspeedgrowth, Boughtlevel) * Dropspeedmult;

    public void Setauto(bool on)
    {

        Autoon = on;
        SaveSystem.Data.autoOn = on;
        SaveSystem.Write();
        Onchanged?.Invoke();
    }
}