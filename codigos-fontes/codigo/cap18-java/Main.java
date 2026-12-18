import java.util.Map;
import java.util.Optional;
import java.util.concurrent.CompletableFuture;

public class Main {
    sealed interface Forma permits Quadrado, Retangulo {}
    record Quadrado(int lado) implements Forma {}
    record Retangulo(int largura, int altura) implements Forma {}

    static <T extends Comparable<T>> T maior(T a, T b) {
        return a.compareTo(b) > 0 ? a : b;
    }

    static int area(Forma forma) {
        return switch (forma) {
            case Quadrado q -> q.lado() * q.lado();
            case Retangulo(int largura, int altura) -> largura * altura;
        };
    }

    public static void main(String[] args) {
        System.out.println(maior(3, 7));

        Map<Integer, String> nomes = Map.of(1, "Ana");
        Optional<String> nome = Optional.ofNullable(nomes.get(2));
        System.out.println(nome.orElse("sem valor"));

        CompletableFuture<Integer> futuro = CompletableFuture.supplyAsync(() -> 42);
        System.out.println(futuro.join());

        System.out.println(area(new Quadrado(3)) + " e " + area(new Retangulo(2, 5)));
    }
}
