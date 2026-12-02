public class Potion : GameItem
{
    private int healAmount;
    private int manaRestore;
    private int effectDuration;
    private int maxStack;
    private string potionType;

    // 생성자
    public Potion(string name, int price, string rarity, int itemId,
                  int healAmount, int manaRestore,
                  int effectDuration, int maxStack, string potionType)
        : base(name, price, rarity, itemId)
    {
        this.healAmount = healAmount;
        this.manaRestore = manaRestore;
        this.effectDuration = effectDuration;
        this.maxStack = maxStack;
        this.potionType = potionType;
    }

    // 포션 정보 출력
    public void PrintPotionInfo()
    {
        PrintItemInfo();

        Console.WriteLine("체력 회복량: " + healAmount);
        Console.WriteLine("마나 회복량: " + manaRestore);
        Console.WriteLine("효과 지속시간: " + effectDuration);
        Console.WriteLine("최대 중첩 수: " + maxStack);
        Console.WriteLine("포션 종류: " + potionType);
    }
}