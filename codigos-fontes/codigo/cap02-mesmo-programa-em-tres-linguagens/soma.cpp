#include <iostream>
#include <vector>

int main() {
    std::vector<int> valores = {3, 1, 4, 1, 5};
    int soma = 0;
    for (int valor : valores) {
        soma += valor;
    }
    std::cout << "soma=" << soma << "\n";
    return 0;
}
