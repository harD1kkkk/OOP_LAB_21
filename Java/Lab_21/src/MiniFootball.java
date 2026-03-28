class MiniFootball extends Football {
    private boolean indoor;

    public MiniFootball() {}

    public MiniFootball(String name, int players, int fieldSize, boolean indoor) {
        super(name, players, fieldSize);
        this.indoor = indoor;
    }

    public MiniFootball(MiniFootball other) {
        super(other);
        this.indoor = other.indoor;
    }

    public void input() {
        super.input();
        java.util.Scanner sc = new java.util.Scanner(System.in);
        System.out.print("Indoor (true/false): ");
        indoor = sc.nextBoolean();
    }

    public String toString() {
        return super.toString() + ", Indoor: " + indoor;
    }
}
