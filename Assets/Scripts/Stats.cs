using System;
using System.Collections.Generic;
using Unity.Properties;
using UnityEngine;

[Serializable]
public struct Skills
{
    public ulong skills;

    [CreateProperty]
    public int Shooting
    {
        get => (int)((skills >> 59) & 0x1FUL);
        set
        {
          int clamp = Math.Clamp(value, 0, 31);
          skills &= ~(0x1FUL << 59);
          skills |= (ulong)clamp << 59;
        }
    }
    [CreateProperty]
    public int Melee
    {
        get => (int)((skills >> 54) & 0x1FUL);
        set
        {
          int clamp = Math.Clamp(value, 0, 31);
          skills &= ~(0x1FUL << 54);
          skills |= (ulong)clamp << 54;
        }
    }
    [CreateProperty]
    public int Unarmed
    {
        get => (int)((skills >> 49) & 0x1FUL);
        set
        {
            int clamp = Math.Clamp(value, 0, 31);
            skills &= ~(0x1FUL << 49);
            skills |= (ulong)clamp << 49;
        }
    }
    [CreateProperty]
    public int Speech
    {
        get => (int)((skills >> 44) & 0x1FUL);
        set
        {
            int clamp = Math.Clamp(value, 0, 31);
            skills &= ~(0x1FUL << 44);
            skills |= (ulong)clamp << 44;
        }
    }
    [CreateProperty]
    public int Aura
    {
        get => (int)((skills >> 39) & 0x1FUL);
        set
        {
            int clamp = Math.Clamp(value, 0, 31);
            skills &= ~(0x1FUL << 39);
            skills |= (ulong)clamp << 39;
        }
    }
    [CreateProperty]
    public int Infil
    {
        get => (int)((skills >> 34) & 0x1FUL);
        set
        {
            int clamp = Math.Clamp(value, 0, 31);
            skills &= ~(0x1FUL << 34);
            skills |= (ulong)clamp << 34;
        }
    }
    [CreateProperty]
    public int Intellect
    {
        get => (int)((skills >> 29) & 0x1FUL);
        set
        {
            int clamp = Math.Clamp(value, 0, 31);
            skills &= ~(0x1FUL << 29);
            skills |= (ulong)clamp << 29;
        }
    }
    [CreateProperty]
    public int Tech
    {
        get => (int)((skills >> 24) & 0x1FUL);
        set
        {
            int clamp = Math.Clamp(value, 0, 31);
            skills &= ~(0x1FUL << 24);
            skills |= (ulong)clamp << 24;
        }
    }
    [CreateProperty]
    public int Medicine
    {
        get => (int)((skills >> 19) & 0x1FUL);
        set
        {
            int clamp = Math.Clamp(value, 0, 31);
            skills &= ~(0x1FUL << 19);
            skills |= (ulong)clamp << 19;
        }
    }
    [CreateProperty]
    public int Strength
    {
        get => (int)((skills >> 14) & 0x1FUL);
        set
        {
            int clamp = Math.Clamp(value, 0, 31);
            skills &= ~(0x1FUL << 14);
            skills |= (ulong)clamp << 14;
        }
    }
    [CreateProperty]
    public int Constitution
    {
        get => (int)((skills >> 9) & 0x1FUL);
        set
        {
            int clamp = Math.Clamp(value, 0, 31);
            skills &= ~(0x1FUL << 9);
            skills |= (ulong)clamp << 9;
        }
    }
    [CreateProperty]
    public int Acrobatics
    {
        get => (int)((skills >> 4) & 0x1FUL);
        set
        {
            int clamp = Math.Clamp(value, 0, 31);
            skills &= ~(0x1FUL << 4);
            skills |= (ulong)clamp << 4;
        }
    }
    [CreateProperty]
    public int Luck
    {
        get => (int)((skills) & 0xFUL);
        set
        {
            int clamp = Math.Clamp(value, 0, 15);
            skills &= ~0xFUL;
#pragma warning disable CS0675 // Bitwise-or operator used on a sign-extended operand
            skills |= (ulong)clamp;
#pragma warning restore CS0675 // Bitwise-or operator used on a sign-extended operand
        }
    }

    
}



[CreateAssetMenu(menuName = "Custom/Stats")]
public class Stats : ScriptableObject
{
    public Skills skills;
    public uint Level;
    
    public List<string> perks = new List<string>();
    public int Get(PerkStat stat) => stat switch
{
    PerkStat.Shooting => skills.Shooting,
    PerkStat.Luck     => skills.Luck,
    PerkStat.Level    => (int)Level,
    _ => throw new System.ArgumentOutOfRangeException(nameof(stat), stat, null)
};
    
}


