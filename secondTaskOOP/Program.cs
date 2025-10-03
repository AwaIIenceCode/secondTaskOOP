using System;

class Player
{
    private string _name;
    private int _level, _health;
    public Player(string name)
    {
        if (string.IsNullOrEmpty(name)) throw new ArgumentException("Name cannot be empty!");
        this._name = name;
        this._level = 1;
        this._health = 100;
    }
    public Player(string name, int level) : this(name)
    {
        this._level = (level >= 1 && level <= 100) ? level : 1;
    }
    public Player(string name, int level, int health) : this(name, level)
    {
        this._health = (health >= 1 && health <= 100) ? health : 100;
    }
    public void Print()
    {
        Console.WriteLine($"Player: {_name}, Level: {_level}, Health: {_health}");
    }
}
class Program
{
    static void Main()
    {
        Player player1 = new Player("Alex");
        Player player2 = new Player("Bob", 5);
        Player player3 = new Player("Charlie", 10, 50);

        player1.Print();
        player2.Print();
        player3.Print();
    }
}