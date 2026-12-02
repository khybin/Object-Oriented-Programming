public class Weapon : GameItem
{
    private int attackPower;
    private string weaponType;
    private float criticalRate;
    private int durability;

    // 생성자
    public Weapon(string name, int price, string rarity, int itemId,
                  int attackPower, string weaponType,
                  float criticalRate, int durability)
        : base(name, price, rarity, itemId)
    {
        this.attackPower = attackPower;
        this.weaponType = weaponType;
        this.criticalRate = criticalRate;
        this.durability = durability;
    }

    // 무기 정보 출력
    public void PrintWeaponInfo()
    {
        PrintItemInfo();

        Console.WriteLine("공격력: " + attackPower);
        Console.WriteLine("무기 종류: " + weaponType);
        Console.WriteLine("치명타 확률: " + criticalRate);
        Console.WriteLine("내구도: " + durability);
    }
}