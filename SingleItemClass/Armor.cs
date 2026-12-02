public class Armor : GameItem
{
    private int defense;
    private string armorType;
    private int resistance;
    private int armorDurability;
    private float weight;
    private int requiredLevel;
    private string setName;

    // 생성자
    public Armor(string name, int price, string rarity, int itemId,
                 int defense, string armorType, int resistance,
                 int armorDurability, float weight,
                 int requiredLevel, string setName)
        : base(name, price, rarity, itemId)
    {
        this.defense = defense;
        this.armorType = armorType;
        this.resistance = resistance;
        this.armorDurability = armorDurability;
        this.weight = weight;
        this.requiredLevel = requiredLevel;
        this.setName = setName;
    }

    // 방어구 정보 출력
    public void PrintArmorInfo()
    {
        PrintItemInfo();

        Console.WriteLine("방어력: " + defense);
        Console.WriteLine("방어구 종류: " + armorType);
        Console.WriteLine("저항력: " + resistance);
        Console.WriteLine("내구도: " + armorDurability);
        Console.WriteLine("무게: " + weight);
        Console.WriteLine("요구 레벨: " + requiredLevel);
        Console.WriteLine("세트 이름: " + setName);
    }
}