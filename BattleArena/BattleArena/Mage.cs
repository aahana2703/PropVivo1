class Mage : Character
{
    public Mage(string name) : base(name) { }        //: base(name) calls the constructor of the parent class, Character
    public void Fireball()
    {
        Console.WriteLine($"{Name} casts Fireball!");
    }
}
    

