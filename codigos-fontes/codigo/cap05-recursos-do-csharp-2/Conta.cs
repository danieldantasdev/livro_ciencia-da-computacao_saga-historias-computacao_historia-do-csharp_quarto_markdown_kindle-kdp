namespace RecursosDoCSharp2
{
    partial class Conta
    {
        private decimal saldo;

        public Conta(decimal saldoInicial)
        {
            saldo = saldoInicial;
        }

        public void Depositar(decimal valor)
        {
            saldo += valor;
        }
    }
}
