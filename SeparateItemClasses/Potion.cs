// PPT 7~9페이지
using System;

public class Potion
{
    // 공통 필드
    public string Name;
    public int Price;
    public string Rarity;
    public int ItemId;

    // 포션 전용 필드
    public int HealAmount;
    public int ManaRestore;
    public int EffectDuration;
    public int MaxStack;
    public string PotionType;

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
        Console.WriteLine("[포션 정보]");
        Console.WriteLine("- 체력 회복량: " + HealAmount);
        Console.WriteLine("- 마나 회복량: " + ManaRestore);
        Console.WriteLine("- 효과 지속시간: " + EffectDuration);
        Console.WriteLine("- 최대 중첩 수: " + MaxStack);
        Console.WriteLine("- 포션 종류: " + PotionType);
    }
}
