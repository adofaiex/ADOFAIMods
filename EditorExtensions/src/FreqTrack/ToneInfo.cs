using System;
using System.Collections.Generic;
using System.Reflection;

namespace EditorExtensions.FreqTrack;

public class ToneInfo : Tuple<Pitch,double>
{
    // 基于十二平均律的音符频率，以A4=440Hz为参考
    public static readonly ToneInfo C0 = new(Pitch.C0, 16.352);
    public static readonly ToneInfo Cs0 = new(Pitch.Cs0, 17.324);
    public static readonly ToneInfo D0 = new(Pitch.D0, 18.354);
    public static readonly ToneInfo Ds0 = new(Pitch.Ds0, 19.445);
    public static readonly ToneInfo E0 = new(Pitch.E0, 20.602);
    public static readonly ToneInfo F0 = new(Pitch.F0, 21.827);
    public static readonly ToneInfo Fs0 = new(Pitch.Fs0, 23.125);
    public static readonly ToneInfo G0 = new(Pitch.G0, 24.500);
    public static readonly ToneInfo Gs0 = new(Pitch.Gs0, 25.957);
    public static readonly ToneInfo A0 = new(Pitch.A0, 27.500);
    public static readonly ToneInfo As0 = new(Pitch.As0, 29.135);
    public static readonly ToneInfo B0 = new(Pitch.B0, 30.868);
    
    public static readonly ToneInfo C1 = new(Pitch.C1, 32.703);
    public static readonly ToneInfo Cs1 = new(Pitch.Cs1, 34.648);
    public static readonly ToneInfo D1 = new(Pitch.D1, 36.708);
    public static readonly ToneInfo Ds1 = new(Pitch.Ds1, 38.891);
    public static readonly ToneInfo E1 = new(Pitch.E1, 41.203);
    public static readonly ToneInfo F1 = new(Pitch.F1, 43.654);
    public static readonly ToneInfo Fs1 = new(Pitch.Fs1, 46.249);
    public static readonly ToneInfo G1 = new(Pitch.G1, 48.999);
    public static readonly ToneInfo Gs1 = new(Pitch.Gs1, 51.913);
    public static readonly ToneInfo A1 = new(Pitch.A1, 55.000);
    public static readonly ToneInfo As1 = new(Pitch.As1, 58.270);
    public static readonly ToneInfo B1 = new(Pitch.B1, 61.735);
    
    public static readonly ToneInfo C2 = new(Pitch.C2, 65.406);
    public static readonly ToneInfo Cs2 = new(Pitch.Cs2, 69.296);
    public static readonly ToneInfo D2 = new(Pitch.D2, 73.416);
    public static readonly ToneInfo Ds2 = new(Pitch.Ds2, 77.782);
    public static readonly ToneInfo E2 = new(Pitch.E2, 82.407);
    public static readonly ToneInfo F2 = new(Pitch.F2, 87.307);
    public static readonly ToneInfo Fs2 = new(Pitch.Fs2, 92.499);
    public static readonly ToneInfo G2 = new(Pitch.G2, 97.999);
    public static readonly ToneInfo Gs2 = new(Pitch.Gs2, 103.826);
    public static readonly ToneInfo A2 = new(Pitch.A2, 110.000);
    public static readonly ToneInfo As2 = new(Pitch.As2, 116.541);
    public static readonly ToneInfo B2 = new(Pitch.B2, 123.471);
    
    public static readonly ToneInfo C3 = new(Pitch.C3, 130.813);
    public static readonly ToneInfo Cs3 = new(Pitch.Cs3, 138.591);
    public static readonly ToneInfo D3 = new(Pitch.D3, 146.832);
    public static readonly ToneInfo Ds3 = new(Pitch.Ds3, 155.563);
    public static readonly ToneInfo E3 = new(Pitch.E3, 164.814);
    public static readonly ToneInfo F3 = new(Pitch.F3, 174.614);
    public static readonly ToneInfo Fs3 = new(Pitch.Fs3, 184.997);
    public static readonly ToneInfo G3 = new(Pitch.G3, 195.998);
    public static readonly ToneInfo Gs3 = new(Pitch.Gs3, 207.652);
    public static readonly ToneInfo A3 = new(Pitch.A3, 220.000);
    public static readonly ToneInfo As3 = new(Pitch.As3, 233.082);
    public static readonly ToneInfo B3 = new(Pitch.B3, 246.942);
    
    public static readonly ToneInfo C4 = new(Pitch.C4, 261.626);
    public static readonly ToneInfo Cs4 = new(Pitch.Cs4, 277.183);
    public static readonly ToneInfo D4 = new(Pitch.D4, 293.665);
    public static readonly ToneInfo Ds4 = new(Pitch.Ds4, 311.127);
    public static readonly ToneInfo E4 = new(Pitch.E4, 329.628);
    public static readonly ToneInfo F4 = new(Pitch.F4, 349.228);
    public static readonly ToneInfo Fs4 = new(Pitch.Fs4, 369.994);
    public static readonly ToneInfo G4 = new(Pitch.G4, 391.995);
    public static readonly ToneInfo Gs4 = new(Pitch.Gs4, 415.305);
    public static readonly ToneInfo A4 = new(Pitch.A4, 440.000);
    public static readonly ToneInfo As4 = new(Pitch.As4, 466.164);
    public static readonly ToneInfo B4 = new(Pitch.B4, 493.883);
    
    public static readonly ToneInfo C5 = new(Pitch.C5, 523.251);
    public static readonly ToneInfo Cs5 = new(Pitch.Cs5, 554.365);
    public static readonly ToneInfo D5 = new(Pitch.D5, 587.330);
    public static readonly ToneInfo Ds5 = new(Pitch.Ds5, 622.254);
    public static readonly ToneInfo E5 = new(Pitch.E5, 659.255);
    public static readonly ToneInfo F5 = new(Pitch.F5, 698.456);
    public static readonly ToneInfo Fs5 = new(Pitch.Fs5, 739.989);
    public static readonly ToneInfo G5 = new(Pitch.G5, 783.991);
    public static readonly ToneInfo Gs5 = new(Pitch.Gs5, 830.609);
    public static readonly ToneInfo A5 = new(Pitch.A5, 880.000);
    public static readonly ToneInfo As5 = new(Pitch.As5, 932.328);
    public static readonly ToneInfo B5 = new(Pitch.B5, 987.767);
    
    public static readonly ToneInfo C6 = new(Pitch.C6, 1046.502);
    public static readonly ToneInfo Cs6 = new(Pitch.Cs6, 1108.731);
    public static readonly ToneInfo D6 = new(Pitch.D6, 1174.659);
    public static readonly ToneInfo Ds6 = new(Pitch.Ds6, 1244.508);
    public static readonly ToneInfo E6 = new(Pitch.E6, 1318.510);
    public static readonly ToneInfo F6 = new(Pitch.F6, 1396.913);
    public static readonly ToneInfo Fs6 = new(Pitch.Fs6, 1479.978);
    public static readonly ToneInfo G6 = new(Pitch.G6, 1567.982);
    public static readonly ToneInfo Gs6 = new(Pitch.Gs6, 1661.219);
    public static readonly ToneInfo A6 = new(Pitch.A6, 1760.000);
    public static readonly ToneInfo As6 = new(Pitch.As6, 1864.655);
    public static readonly ToneInfo B6 = new(Pitch.B6, 1975.533);
    
    public static readonly ToneInfo C7 = new(Pitch.C7, 2093.005);
    public static readonly ToneInfo Cs7 = new(Pitch.Cs7, 2217.461);
    public static readonly ToneInfo D7 = new(Pitch.D7, 2349.318);
    public static readonly ToneInfo Ds7 = new(Pitch.Ds7, 2489.016);
    public static readonly ToneInfo E7 = new(Pitch.E7, 2637.020);
    public static readonly ToneInfo F7 = new(Pitch.F7, 2793.826);
    public static readonly ToneInfo Fs7 = new(Pitch.Fs7, 2959.955);
    public static readonly ToneInfo G7 = new(Pitch.G7, 3135.963);
    public static readonly ToneInfo Gs7 = new(Pitch.Gs7, 3322.438);
    public static readonly ToneInfo A7 = new(Pitch.A7, 3520.000);
    public static readonly ToneInfo As7 = new(Pitch.As7, 3729.310);
    public static readonly ToneInfo B7 = new(Pitch.B7, 3951.066);
    
    public static readonly ToneInfo C8 = new(Pitch.C8, 4186.009);
    public static readonly ToneInfo Cs8 = new(Pitch.Cs8, 4434.922);
    public static readonly ToneInfo D8 = new(Pitch.D8, 4698.636);
    public static readonly ToneInfo Ds8 = new(Pitch.Ds8, 4978.032);
    public static readonly ToneInfo E8 = new(Pitch.E8, 5274.041);
    public static readonly ToneInfo F8 = new(Pitch.F8, 5587.652);
    public static readonly ToneInfo Fs8 = new(Pitch.Fs8, 5919.911);
    public static readonly ToneInfo G8 = new(Pitch.G8, 6271.927);
    public static readonly ToneInfo Gs8 = new(Pitch.Gs8, 6644.875);
    public static readonly ToneInfo A8 = new(Pitch.A8, 7040.000);
    public static readonly ToneInfo As8 = new(Pitch.As8, 7458.620);
    public static readonly ToneInfo B8 = new(Pitch.B8, 7902.133);

    public static Dictionary<string, ToneInfo> allTones = new();

    public static void Init()
    {
        if (allTones.Count > 0) return; // 避免重复初始化
        
        FieldInfo[] allField = typeof(ToneInfo).GetFields(BindingFlags.Public | BindingFlags.Static);
        foreach (var field in allField)
        {
            // 只处理 ToneInfo 类型的字段
            if (field.FieldType == typeof(ToneInfo))
            {
                var val = field.GetValue(null) as ToneInfo;
                if (val != null)
                {
                    string key = $"{val.Item1.ToString().Replace('s', '#')} ({val.Item2})";
                    if (!allTones.ContainsKey(key))
                    {
                        allTones.Add(key, val);
                    }
                }
            }
        }
    }
    private ToneInfo(Pitch pitch, double hz) : base(pitch, hz)
    {
    }
}

public enum Pitch
{
    C0,
    Cs0,
    D0,
    Ds0,
    E0,
    F0,
    Fs0,
    G0,
    Gs0,
    A0,
    As0,
    B0,
    C1,
    Cs1,
    D1,
    Ds1,
    E1,
    F1,
    Fs1,
    G1,
    Gs1,
    A1,
    As1,
    B1,
    C2,
    Cs2,
    D2,
    Ds2,
    E2,
    F2,
    Fs2,
    G2,
    Gs2,
    A2,
    As2,
    B2,
    C3,
    Cs3,
    D3,
    Ds3,
    E3,
    F3,
    Fs3,
    G3,
    Gs3,
    A3,
    As3,
    B3,
    C4,
    Cs4,
    D4,
    Ds4,
    E4,
    F4,
    Fs4,
    G4,
    Gs4,
    A4,
    As4,
    B4,
    C5,
    Cs5,
    D5,
    Ds5,
    E5,
    F5,
    Fs5,
    G5,
    Gs5,
    A5,
    As5,
    B5,
    C6,
    Cs6,
    D6,
    Ds6,
    E6,
    F6,
    Fs6,
    G6,
    Gs6,
    A6,
    As6,
    B6,
    C7,
    Cs7,
    D7,
    Ds7,
    E7,
    F7,
    Fs7,
    G7,
    Gs7,
    A7,
    As7,
    B7,
    C8,
    Cs8,
    D8,
    Ds8,
    E8,
    F8,
    Fs8,
    G8,
    Gs8,
    A8,
    As8,
    B8,
}