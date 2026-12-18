import kotlinx.coroutines.delay
import kotlinx.coroutines.runBlocking

sealed interface Forma
data class Quadrado(val lado: Int) : Forma
data class Retangulo(val largura: Int, val altura: Int) : Forma

fun <T : Comparable<T>> maior(a: T, b: T): T = if (a > b) a else b

fun area(forma: Forma): Int = when (forma) {
    is Quadrado -> forma.lado * forma.lado
    is Retangulo -> forma.largura * forma.altura
}

suspend fun obter(): Int {
    delay(10)
    return 42
}

fun main() = runBlocking {
    println(maior(3, 7))

    val nomes = mapOf(1 to "Ana")
    val nome: String? = nomes[2]
    println(nome ?: "sem valor")

    println(obter())

    println("${area(Quadrado(3))} e ${area(Retangulo(2, 5))}")
}
