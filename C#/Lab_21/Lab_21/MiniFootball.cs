class MiniFootball : Football
{
    private bool indoor;

    public bool Indoor
    {
        get => indoor;
        set => indoor = value;
    }

    public MiniFootball() { }

    public MiniFootball(string name, int players, int fieldSize, bool indoor)
        : base(name, players, fieldSize)
    {
        this.indoor = indoor;
    }

    public MiniFootball(MiniFootball other) : base(other)
    {
        indoor = other.indoor;
    }

    public override void Input()
    {
        base.Input();
        Console.Write("Indoor (true/false): ");
        indoor = bool.Parse(Console.ReadLine());
    }

    public override string ToString()
    {
        return base.ToString() + $", Indoor: {indoor}";
    }
}
