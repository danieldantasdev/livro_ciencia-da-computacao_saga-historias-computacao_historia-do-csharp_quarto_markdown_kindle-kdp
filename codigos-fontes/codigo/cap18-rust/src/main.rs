use std::collections::HashMap;
use std::time::Duration;

enum Forma {
    Quadrado(i32),
    Retangulo(i32, i32),
}

fn maior<T: PartialOrd>(a: T, b: T) -> T {
    if a > b { a } else { b }
}

fn area(forma: &Forma) -> i32 {
    match forma {
        Forma::Quadrado(lado) => lado * lado,
        Forma::Retangulo(largura, altura) => largura * altura,
    }
}

async fn obter() -> i32 {
    tokio::time::sleep(Duration::from_millis(10)).await;
    42
}

#[tokio::main]
async fn main() {
    println!("{}", maior(3, 7));

    let nomes: HashMap<i32, &str> = HashMap::from([(1, "Ana")]);
    println!("{}", nomes.get(&2).copied().unwrap_or("sem valor"));

    println!("{}", obter().await);

    println!("{} e {}", area(&Forma::Quadrado(3)), area(&Forma::Retangulo(2, 5)));
}
