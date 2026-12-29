using System;



public enum PerkStat 
{ 
    Shooting, 
    Luck, 
    Level 
}

[Serializable]
public struct Requirement
{
    public  PerkStat StatReq;
    public int NumReq;

    public Requirement(PerkStat Stat, int Num) { StatReq = Stat; NumReq = Num; }
}


