using System;

namespace ContaCorrente.ConsoleApp.Entidades;

public class Conta
{
    public int id;
    public string titular;
    public decimal saldo;
    public decimal limiteDebito;

    public void Sacar(decimal valorSaque)
    {
        decimal limiteSaque = saldo + limiteDebito;

        if (valorSaque > limiteSaque)
        {
            Console.WriteLine("Limite de saque foi ultrapassado!");
            Console.ReadLine();
            return;
        }

        saldo -= valorSaque;

        Console.WriteLine($"O saque no valor de R$ {valorSaque} foi efetuado com sucesso!");
        Console.ReadLine();
    }
    public void Depositar(decimal valorDeposito)
    {
        saldo += valorDeposito;

        Console.WriteLine($"O depósito no valor de {valorDeposito}, foi efetuado com sucesso!");
        Console.ReadLine();
    }
    public void Transferir(decimal valorTransferencia, Conta contaDestino)
    {
        decimal limiteSaque = saldo + limiteDebito;

        if (valorTransferencia > limiteSaque)
        {
            Console.WriteLine("Limite de saque foi ultrapassado!");
            Console.ReadLine();
            return;
        }

        this.Sacar(valorTransferencia);
        contaDestino.Depositar(valorTransferencia);
    }

    public void visualizarSaldo()
    {
        Console.WriteLine($"O saldo da conta é de: R$ {saldo}");
        Console.ReadLine();
    }
}
