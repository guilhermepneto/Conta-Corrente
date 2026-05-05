using ContaCorrente.ConsoleApp.Entidades;

Conta contaGuilherme = new Conta();
contaGuilherme.id = 1;
contaGuilherme.titular = "Guilherme";
contaGuilherme.saldo = 1000;
contaGuilherme.limiteDebito = 800;

Conta contaQualquer = new Conta();
contaQualquer.id = 2;
contaQualquer.titular = "Aleatório";
contaQualquer.saldo = 6000;
contaQualquer.limiteDebito = 4000;


while (true)
{
    Console.Clear();
    Console.WriteLine("---------------------------------------------");
    Console.WriteLine($"Conta Corrente");
    Console.WriteLine("---------------------------------------------");
    Console.WriteLine("1 - Saque");
    Console.WriteLine("2 - Depósito");
    Console.WriteLine("3 - Transferência");
    Console.WriteLine("4 - Consulta de Saldo");
    Console.WriteLine("S - Sair");
    Console.WriteLine("---------------------------------------------");
    Console.Write("> ");
    string? opcaoMenu = Console.ReadLine();

    if (opcaoMenu?.ToUpper() == "S")
        break;

    if (opcaoMenu == "1")
    {
        Console.Write("Digite o valor do saque: R$ ");
        decimal valorSaque = Convert.ToDecimal(Console.ReadLine());

        contaGuilherme.Sacar(valorSaque);

    }
    else if (opcaoMenu == "2")
    {
        Console.Write("Digite o valor do depósito: R$ ");
        decimal valorDeposito = Convert.ToDecimal(Console.ReadLine());

        contaGuilherme.Depositar(valorDeposito);

    }
    else if (opcaoMenu == "3")
    {
        Console.Write("Digite o valor da transferência: R$ ");
        decimal valorTransferencia = Convert.ToDecimal(Console.ReadLine());

        contaGuilherme.Transferir(valorTransferencia, contaQualquer);
    }
    else if (opcaoMenu == "4")
    {
        contaGuilherme.visualizarSaldo();
    }
}
