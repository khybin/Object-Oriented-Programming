// PPT 7~9페이지
using System;

internal class Program {
    static void Main(string[] args) {
        // 실행 확인용 코드 (PPT에는 클래스 선언만 제시됨)
        Weapon weapon = new Weapon();
        weapon.Name = "철검";
        weapon.Price = 1000;
        weapon.Rarity = "일반";
        weapon.ItemId = 101;
        weapon.AttackPower = 25;
        weapon.WeaponType = "검";
        weapon.CriticalRate = 0.15;
        weapon.Durability = 100;
        weapon.PrintInfo();
        Console.WriteLine();

        Armor armor = new Armor();
        armor.Name = "철갑옷";
        armor.Price = 1500;
        armor.Rarity = "일반";
        armor.ItemId = 102;
        armor.Defense = 20;
        armor.ArmorType = "갑옷";
        armor.Resistance = 10;
        armor.ArmorDurability = 80;
        armor.Weight = 5.5;
        armor.SetName = "기사 세트";
        armor.PrintInfo();
        Console.WriteLine();

        Potion potion = new Potion();
        potion.Name = "회복 포션";
        potion.Price = 100;
        potion.Rarity = "일반";
        potion.ItemId = 103;
        potion.HealAmount = 50;
        potion.ManaRestore = 0;
        potion.EffectDuration = 0;
        potion.MaxStack = 10;
        potion.PotionType = "체력 회복";
        potion.PrintInfo();
    }
}
