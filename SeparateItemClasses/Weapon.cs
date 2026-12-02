// PPT 7~9페이지
using System;

public class Weapon
{
    // 공통 필드
    public string Name;
    public int Price;
    public string Rarity;
    public int ItemId;

    // 무기 전용 필드
    public int AttackPower;
    public string WeaponType;
    public double CriticalRate;
    public int Durability;

    public void PrintInfo()
    {
        // 모든 아이템의 공통 정보 출력
        Console.WriteLine("---------- 아이템 정보 ----------");
        Console.WriteLine("아이템 이름: " + Name);
        Console.WriteLine("가격: " + Price);
        Console.WriteLine("등급: " + Rarity);
        Console.WriteLine("아이템 번호: " + ItemId);

        // 카테고리별 특수 정보 출력
        Console.WriteLine("---------- 상세 정보 ----------");
        Console.WriteLine("[무기 정보]");
        Console.WriteLine("- 공격력: " + AttackPower);
        Console.WriteLine("- 무기 종류: " + WeaponType);
        Console.WriteLine("- 치명타 확률: " + CriticalRate);
        Console.WriteLine("- 내구도: " + Durability);
    }
}
