class Football extends SportGame {
    protected int fieldSize;

    public Football() {}

    public Football(String name, int players, int fieldSize) {
        super(name, players);
        this.fieldSize = fieldSize;
    }

    public Football(Football other) {
        super(other);
        this.fieldSize = other.fieldSize;
    }

    public void input() {
        super.input();
        java.util.Scanner sc = new java.util.Scanner(System.in);
        System.out.print("Field size: ");
        fieldSize = sc.nextInt();
    }

    public String toString() {
        return super.toString() + ", Field: " + fieldSize;
    }
}
