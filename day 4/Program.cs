//class Character
//{
//    public virtual void Attack()
//    {
//        Console.WriteLine("Character attacks");
//    }
//}
//class Warrior : Character
//{
//    public override void Attack()
//    {
//        Console.WriteLine("Warrior use sword");

//    }
//}
//class Mage : Character
//{
//    public override void Attack()
//    {
//        Console.WriteLine("mage use magic");
//    }
//}
//interface IFlyable
//{
//    void Fly();
//}
//class Dragon : Character, IFlyable
//{
//    public void Fly()
//    {
//        Console.WriteLine("Dragon is flying");
//    }
//}
//class Program
//{
//    public static void Main()
//    {
//        Warrior w = new Warrior();
//        Mage m = new Mage();
//        Dragon d = new Dragon();

//        w.Attack();
//        m.Attack();
//        d.Fly();
//    }
//}




//int[] prices = { 450, 120, 890, 300 };
//Array.Sort(prices);
//Array.Reverse(prices);
//foreach(int price in prices)
//{
//    Console.Write($"{price} ,");
//}
//Console.WriteLine(prices[0]);

var studentScores = new Dictionary<string, int>
{
    {"aarav", 98 },
    {"priya", 94 }
};

foreach (var entry in studentScores)
{
    Console.WriteLine($"{entry. Key}:{entry.Value}");
}