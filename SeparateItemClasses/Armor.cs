// PPT 7~9페이지
using System;

public class Armor
{
    // 공통 필드
    public string Name;
    public int Price;
    public string Rarity;
    public int ItemId;

    // 방어구 전용 필드
    public int Defense;
    public string ArmorType;
    public int Resistance;
    public int ArmorDurability;
    public double Weight;
    public string SetName;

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
        Console.WriteLine("[방어구 정보]");
        Console.WriteLine("- 방어력: " + Defense);
        Console.WriteLine("- 방어구 종류: " + ArmorType);
        Console.WriteLine("- 저항력: " + Resistance);
        Console.WriteLine("- 내구도: " + ArmorDurability);
        Console.WriteLine("- 무게: " + Weight);
        Console.WriteLine("- 세트 이름: " + SetName);
    }
}
