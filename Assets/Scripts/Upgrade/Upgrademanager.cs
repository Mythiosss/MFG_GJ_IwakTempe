using System;
using UnityEngine;

public enum Upgradetipe { AutoDrop, DropSpeed, Rollsperclick, BuySpeed }

public class Upgrademanager : MonoBehaviour
{
    public static Upgrademanager Instance { get; private set; }

    [SerializeField] private int Maxlvl = 10;

    public int PAutodrop;
    public int Pdropspeed;
    public int PRollperclick;
    public int PBuyspeed;
    public bool Autoon = true;

    [SerializeField] private float Dropspeedperlevel;
    [SerializeField] private float Baseautorate;
    [SerializeField] private float Buyspeedperlevel;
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

    public int Getmaxlvl(Upgradetipe type) => type == Upgradetipe.AutoDrop ? 1 : Maxlvl;

    public bool Autodrop => Getlevel(Upgradetipe.AutoDrop) > 0;

    public bool Ismax(Upgradetipe type) => Getlevel(type) >= Getmaxlvl(type);

    public int Getcost(Upgradetipe type)
    {
        int level = Getlevel(type);

        if (type == Upgradetipe.AutoDrop)
        {
            return PAutodrop;
        }
        if (type == Upgradetipe.DropSpeed)
        {
            return Pdropspeed * (level + 1);
        }
        if (type == Upgradetipe.Rollsperclick)
        {
            return PRollperclick * (level + 1);
        }
        return PBuyspeed * (level + 1);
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
    float Rateat(int Boughtlevel) => (Baseautorate + Buyspeedperlevel * Boughtlevel) * Dropspeedmult;

    public void Setauto(bool on)
    {
        Autoon = on;
        SaveSystem.Data.autoOn = on;
        SaveSystem.Write();
    }
}