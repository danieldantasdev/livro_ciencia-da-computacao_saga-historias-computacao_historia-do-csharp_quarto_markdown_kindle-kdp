#include <stdio.h>

int main(void) {
    int valores[] = {3, 1, 4, 1, 5};
    int soma = 0;
    for (int i = 0; i < 5; i++) {
        soma += valores[i];
    }
    printf("soma=%d\n", soma);
    return 0;
}
