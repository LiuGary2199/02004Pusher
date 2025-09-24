using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public class DisuseSure
{
    public static string IndigoMeLap(double a)
    {
        return Math.Round(a, KettleScream.TraitSeason).ToString();
    }

    public static double Trait(double a)
    {
        return Math.Round(a, KettleScream.TraitSeason);
    }

    public static double FoeRodent(string key)
    {
        string s = PlayerPrefs.GetString(key);
        double result = 0;
        NumberFormatInfo nfi = new NumberFormatInfo();
        nfi.NumberDecimalSeparator = ",";

        if (double.TryParse(s, NumberStyles.Any, nfi, out result))
        {
            Debug.Log($"转换结果: {result}");
        }
        else
        {
            Debug.Log($"转换失败:" + s);
        }
        return string.IsNullOrEmpty(s) ? 0 : result;
    }
    public static float LopRodentBylaw(string key)
    {
        string s = PlayerPrefs.GetString(key);
        float result = 0;
        NumberFormatInfo nfi = new NumberFormatInfo();
        nfi.NumberDecimalSeparator = ",";

        if (float.TryParse(s, NumberStyles.Any, nfi, out result))
        {
            Debug.Log($"转换结果: {result}");
        }
        else
        {
            Debug.Log($"转换失败: {s}");
        }
        return string.IsNullOrEmpty(s) ? 0 : result;
    }
}
