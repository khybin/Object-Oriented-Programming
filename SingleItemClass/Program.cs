public class Program {
    static void Main(string[] args) {
        // GameItem 객체 생성
        GameItem item = new GameItem(
            "기본 아이템", 100, "Common", 1
        );

        // Weapon 객체 생성
        Weapon weapon = new Weapon(
            "전설의 검", 5000, "Legendary", 2,
            100, "검", 25.5f, 80
        );

        // Armor 객체 생성
        Armor armor = new Armor(
            "강철 갑옷", 3000, "Rare", 3,
            50, "중갑", 30, 100, 15.5f, 10, "강철 세트"
        );

        // Potion 객체 생성
        Potion potion = new Potion(
            "회복 물약", 200, "Common", 4,
            100, 50, 10, 5, "체력 포션"
        );

        // 정보 출력
        Console.WriteLine("===== GameItem =====");
        item.PrintItemInfo();

        Console.WriteLine("\n===== Weapon =====");
        weapon.PrintWeaponInfo();

        Console.WriteLine("\n===== Armor =====");
        armor.PrintArmorInfo();

        Console.WriteLine("\n===== Potion =====");
        potion.PrintPotionInfo();
    }
}