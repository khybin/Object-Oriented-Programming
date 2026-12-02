// PPT 6페이지
using System;

internal class Program {
    static void Main(string[] args) {
        // 실행 확인용 코드 (PPT에는 GameItem 선언만 제시됨)
        GameItem item = new GameItem();
        item.Name = "철검";
        item.Price = 1000;
        item.Rarity = "일반";
        item.ItemId = 101;
        item.AttackPower = 25;
        item.WeaponType = "검";
        item.CriticalRate = 0.15;
        item.Durability = 100;
        Console.WriteLine("아이템 이름: " + item.Name);
        Console.WriteLine("공격력: " + item.AttackPower);
        Console.WriteLine("무기에 불필요한 방어력: " + item.Defense);
        Console.WriteLine("무기에 불필요한 회복량: " + item.HealAmount);
    }
}
