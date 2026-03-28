class SportGame {
    protected String name;
    protected int players;

    public SportGame() {}

    public SportGame(String name, int players) {
        this.name = name;
        this.players = players;
    }

    public SportGame(SportGame other) {
        this.name = other.name;
        this.players = other.players;
    }

    public void input() {
        java.util.Scanner sc = new java.util.Scanner(System.in);

        System.out.print("Name: ");
        name = sc.nextLine();

        System.out.print("Players: ");
        players = sc.nextInt();
    }

    public String toString() {
        return "Game: " + name + ", Players: " + players;
    }
}
