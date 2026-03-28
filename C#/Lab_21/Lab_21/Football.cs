class Football : SportGame
{
    protected int fieldSize;

    public int FieldSize
    {
        get => fieldSize;
        set => fieldSize = value;
    }

    public Football() { }

    public Football(string name, int players, int fieldSize)
        : base(name, players)
    {
        this.fieldSize = fieldSize;
    }

    public Football(Football other) : base(other)
    {
        fieldSize = other.fieldSize;
    }

    public override void Input()
    {
        base.Input();
        Console.Write("Field size: ");
        fieldSize = int.Parse(Console.ReadLine());
    }

    public override string ToString()
    {
        return base.ToString() + $", Field: {fieldSize}";
    }
}
