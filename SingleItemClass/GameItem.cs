public class GameItem {
    public string name;
    public int price;
    public string rarity;
    public int itemId;

    // 생성자
    public GameItem(string name, int price, string rarity, int itemId) {
        this.name = name;
        this.price = price;
        this.rarity = rarity;
        this.itemId = itemId;
    }

    // 아이템 정보 출력
    public void PrintItemInfo() {
        Console.WriteLine("아이템 이름: " + name);
        Console.WriteLine("가격: " + price);
        Console.WriteLine("등급: " + rarity);
        Console.WriteLine("아이템 번호: " + itemId);
    }
}