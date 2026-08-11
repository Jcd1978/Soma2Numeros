int primeiroNum, segundoNum, soma;

Console.Clear();
Console.WriteLine("Cálculo da soma entre dois números.\n");

Console.Write("Digite o primeiro número: ");
primeiroNum = Convert.ToInt32(Console.ReadLine());

Console.Write("Digite o segundo número: ");
segundoNum = Convert.ToInt32(Console.ReadLine());

soma = primeiroNum + segundoNum;
Console.WriteLine($"\nSoma: {soma}");
Console.WriteLine();