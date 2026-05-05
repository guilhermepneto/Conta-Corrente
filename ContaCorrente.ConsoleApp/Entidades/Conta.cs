using System;

namespace ContaCorrente.ConsoleApp.Entidades;

public static class Conta
{
    public static int id = 1;
    public static decimal saldo = 1200;
    public static decimal limiteDebito = 800;

    public static void Sacar(decimal valorSaque)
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
    public static void Depositar(decimal valorDeposito)
    {
        saldo += valorDeposito;
        Console.WriteLine($"O depósito no valor de {valorDeposito}, foi efetuado com sucesso!");
        Console.ReadLine();
    }

    public static void visualizarSaldo()
    {
        Console.WriteLine($"O saldo da conta é de: R$ {saldo}");
        Console.ReadLine();
    }
}
