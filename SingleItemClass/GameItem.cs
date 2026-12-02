using System;

public class GameItem {
    // 공통 필드
    public string Name = "";
    public int Price;
    public string Rarity = "";
    public int ItemId;

    // 무기 전용 필드
    public int AttackPower;
    public string WeaponType = "";
    public double CriticalRate;
    public int Durability;

    // 방어구 전용 필드
    public int Defense;
    public string ArmorType = "";
    public string Resistance = "";
    public int ArmorDurability;
    public double Weight;
    public int RequiredLevel;
    public string SetName = "";

    // 포션 전용 필드
    public int HealAmount;
    public int ManaRestore;
    public int EffectDuration;
    public int MaxStack;
    public string PotionType = "";
}