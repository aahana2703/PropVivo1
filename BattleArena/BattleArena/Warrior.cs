class Warrior : Character
{
    public Warrior (string name) : base(name) { }        //: base(name) calls the constructor of the parent class, Character
    public void HeavySlash()
    {
        Console.WriteLine($"{Name} usees Heavy Slash!");
    }
    public override void Attack()
    {
        Console.WriteLine($"{Name} swings sword!");
    }
}



