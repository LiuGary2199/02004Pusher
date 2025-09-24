using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UtahHallWrapper : MonoWeightily<UtahHallWrapper>
{
    // Start is called before the first frame update
    void Start()
    {
    }

    public void TireUtahHall()
    {
        TireRubHall();

    }


    private void TireRubHall()
    {
        if (ToilHallWrapper.YewCarpet(CScream.If_IsTireHall) != "done")
        {
            // 新用户 初始化数据
            ToilHallWrapper.HubCarpet(CScream.If_IsTireHall, "done");
            // 新手引导
            ToilHallWrapper.HubCarpet(CScream.If_Rancho_Fly_Wipe_Panel, "new");
            ToilHallWrapper.HubCarpet(CScream.If_first_Roam_Lip_777, "new");
            ToilHallWrapper.HubCarpet(CScream.If_BloomCrab, "new");
            ToilHallWrapper.HubCarpet(CScream.If_Loess_Roam_Lip_Sierra, "new");
            ToilHallWrapper.HubCarpet(CScream.If_Loess_Ere_Ant, "new");
            ToilHallWrapper.HubCarpet(CScream.If_Loess_Flap_Shy, "new");
            ToilHallWrapper.HubCarpet(CScream.Ask_Hero_Tine_us, "new");
            ToilHallWrapper.HubCarpet(CScream.If_Loess_Pest_Aloof, "new");
            

            
            //收集物初始化
            ToilHallWrapper.HubSow(GemsType.Blue.ToString(), 0);
            ToilHallWrapper.HubSow(GemsType.Blue + "All", 0);
            ToilHallWrapper.HubSow(GemsType.Yellow.ToString(), 0);
            ToilHallWrapper.HubSow(GemsType.Yellow + "All", 0);
            ToilHallWrapper.HubSow(GemsType.Silver.ToString(), 0);
            ToilHallWrapper.HubSow(GemsType.Silver + "All", 0);
            ToilHallWrapper.HubSow(GemsType.GoldBar.ToString(), 0);
            ToilHallWrapper.HubSow(GemsType.GoldBar + "All", 0);
            
            // 余额初始化
            ToilHallWrapper.HubIndigo(CScream.If_Such, 0);
            ToilHallWrapper.HubIndigo(CScream.If_PermanenceSuch, 0);
            ToilHallWrapper.HubIndigo(CScream.If_NeonKind, 0);
            ToilHallWrapper.HubIndigo(CScream.If_PermanenceNeonKind, 0);
            ToilHallWrapper.HubIndigo(CScream.If_Either, 0);
            ToilHallWrapper.HubIndigo(CScream.If_PermanenceEither, 0);
            ToilHallWrapper.HubSow(CScream.If_Lease_Luce_Fox, MudHourJaw.instance.UtahHall.base_config.new_user_ball_count);
            ToilHallWrapper.HubSow(CScream.If_PermanenceLife, 30);
            
            ToilHallWrapper.HubIndigo(CScream.If_Period_Dapple_Plank, 1);
            
        }

        // 
        List<GemsDataItem> JobHallGerm= MudHourJaw.instance.UtahHall.Gem_Reward_list;
        foreach (GemsDataItem item in JobHallGerm)
        {
            string gemType = item.gem_type;
            int gemMax = item.gem_limit;
            ToilHallWrapper.HubSow(gemType + "Max", gemMax);
        }
    }

    // 金币
    public double YewNeon()
    {
        return ToilHallWrapper.YewIndigo(CScream.If_NeonKind);
    }

    public double YewPermanenceNeonKind()
    {
        return ToilHallWrapper.YewIndigo(CScream.If_PermanenceNeonKind);
    }

    public void YewNeon(double gold)
    {
        YewNeon(gold, BeauWrapper.Instance.transform);
    }

    public void YewNeon(double gold, Transform startTransform)
    {
        double oldGold = ToilHallWrapper.YewIndigo(CScream.If_NeonKind);
        ToilHallWrapper.HubIndigo(CScream.If_NeonKind, oldGold + gold);
        if (gold > 0)
        {
            ToilHallWrapper.HubIndigo(CScream.If_PermanenceNeonKind,
                ToilHallWrapper.YewIndigo(CScream.If_PermanenceNeonKind) + gold);
        }

        // CorrectHall md = new CorrectHall(oldGold);
        // md.valueTransform = startTransform;
        // CorrectFingerSpoil.GetInstance().Send(CScream.mg_ui_addgold, md);
    }

    // 现金
    public double YewSuch()
    {
       // return ToilHallWrapper.GetDouble(CScream.sv_Cash);
        return CashOutManager.YewVocation().Money;
    }
    
    public double YewPermanenceSuch()
    {
        return ToilHallWrapper.YewIndigo(CScream.If_PermanenceSuch);
    }

    public void YewSuch(double cash)
    {
        //AddCash(cash, BeauWrapper.Instance.transform);
        CashOutManager.YewVocation().AddMoney((float)cash);
    }

    public void YewSuch(double cash, Transform startTransform)
    {
        double oldCash = ToilHallWrapper.YewIndigo(CScream.If_Such);
        double newCash = oldCash + cash;
        ToilHallWrapper.HubIndigo(CScream.If_Such, newCash);
        if (cash > 0)
        {
            double allCash = ToilHallWrapper.YewIndigo(CScream.If_PermanenceSuch);
            ToilHallWrapper.HubIndigo(CScream.If_PermanenceSuch, allCash + cash);
        }
//#if SOHOShop
//        SOHOShopManager.instance.UpdateCash();
//#endif
        // CorrectHall md = new CorrectHall(oldCash);
        // md.valueTransform = startTransform;
        // CorrectFingerSpoil.GetInstance().Send(CScream.mg_ui_addtoken, md);
    }

    //Amazon卡
    public double YewEither()
    {
        return ToilHallWrapper.YewIndigo(CScream.If_Either);
    }
    
    public double YewPermanenceEither()
    {
        return ToilHallWrapper.YewIndigo(CScream.If_PermanenceEither);
    }

    public void YewEither(double amazon)
    {
        YewEither(amazon, BeauWrapper.Instance.transform);
    }

    public void YewEither(double amazon, Transform startTransform)
    {
        double oldAmazon = PlayerPrefs.HasKey(CScream.If_Either)
            ? double.Parse(ToilHallWrapper.YewCarpet(CScream.If_Either))
            : 0;
        double newAmazon = oldAmazon + amazon;
        ToilHallWrapper.HubIndigo(CScream.If_Either, newAmazon);
        if (amazon > 0)
        {
            double allAmazon = ToilHallWrapper.YewIndigo(CScream.If_PermanenceEither);
            ToilHallWrapper.HubIndigo(CScream.If_PermanenceEither, allAmazon + amazon);
        }

        CorrectHall md = new CorrectHall(oldAmazon);
        md.ClothPolitical = startTransform;
        CorrectFingerSpoil.YewVocation().Pool(CScream.So_If_Prevalent, md);
    }


    public int YewLife()
    {
        return ToilHallWrapper.YewSow(CScream.If_Lease_Luce_Fox);
    }

    public void YewLife(int num)
    {
        // ToilHallWrapper.SetInt(CScream.sv_steel_ball_num, ToilHallWrapper.GetInt(CScream.sv_steel_ball_num) + num);
        ToilHallWrapper.HubSow(CScream.If_PermanenceLife, ToilHallWrapper.YewSow(CScream.If_PermanenceLife) + num);
    }


    public void YewTie(GemsType gemsType)
    {
        ToilHallWrapper.HubSow(gemsType.ToString(), ToilHallWrapper.YewSow(gemsType.ToString()) + 1);
        ToilHallWrapper.HubSow(gemsType + "All", ToilHallWrapper.YewSow(gemsType + "All") + 1);
        if (ToilHallWrapper.YewSow(gemsType.ToString()) == ToilHallWrapper.YewSow(gemsType + "Max"))
        {
            DemisePrimeWrapper.Instance.SinkNonstopCaputScore();
        }

    }
}