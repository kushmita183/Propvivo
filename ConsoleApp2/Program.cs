

//Character hero1 = new Character();
//hero1.Name = "Arjun";

//Character hero2 = new Character();
//hero2.Name = "Maya";

//Console.WriteLine($)

//Character hero1 = new Character("Arjun");
//Console.WriteLine($"{hero1.Name} joined! HP {hero1.Health}");

Character hero = new Character("Arjun");
hero.TakeDamage(20);
Console.WriteLine(hero.Health.ToString());