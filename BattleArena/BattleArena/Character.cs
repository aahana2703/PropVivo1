//class Character                              // create character class and two objects
//{
//    public string Name;
//    public int Health = 100;
//}

//class Character                             // initialize objects with constructor
//{
//    public string Name;
//    public int Health = 100;
//    public Character(string name)
//    {
//        Name = name;
//    }
//}


class Character                              // protect health and add TakeDamage method
{
    public string Name;
    public int Health { get; private set; } = 100;
    public Character(string name)
    {
        Name = name;
    }
    public void TakeDamage(int damage)
    {
        if (damage <= 0) return;
        Health -= damage;
    }
    public virtual void Attack()
    {

        Console.WriteLine($"{Name} attacks!");
    }
    public void Attack(int power)
    {
        Console.WriteLine($"{Name} deals {power} damage!");
    }
}



   