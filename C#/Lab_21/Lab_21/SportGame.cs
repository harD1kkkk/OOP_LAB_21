class SportGame
{
    protected string name;
    protected int players;

    public string Name
    {
        get => name;
        set => name = value;
    }

    public int Players
    {
        get => players;
        set => players = value;
    }

    public SportGame() { }

    public SportGame(string name, int players)
    {
        this.name = name;
        this.players = players;
    }

    public SportGame(SportGame other)
    {
        name = other.name;
        players = other.players;
    }

    public virtual void Input()
    {
        Console.Write("Name: ");
        name = Console.ReadLine();

        Console.Write("Players: ");
        players = int.Parse(Console.ReadLine());
    }

    public override string ToString()
    {
        return $"Game: {name}, Players: {players}";
    }
}
