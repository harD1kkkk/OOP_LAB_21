public class Main {
    public static void main(String[] args) {

        java.util.Scanner sc = new java.util.Scanner(System.in);

        while (true) {
            System.out.println("1 - Test MiniFootball");
            System.out.println("0 - Exit");

            int choice = sc.nextInt();

            if (choice == 1) {
                MiniFootball game = new MiniFootball();
                game.input();

                System.out.println("\nObject:");
                System.out.println(game);

                MiniFootball copy = new MiniFootball(game);
                System.out.println("\nCopy:");
                System.out.println(copy);
            } else break;
        }
    }
}
