//Variáves
double valor = 500;
string pagamento = "à vista";

// Condicional
if (valor >= 100 && pagamento == "à vista")
{
    Console.WriteLine($"Desconto de 10% ! Total a pagar R${valor * 0.9}");
}

else
{
    Console.WriteLine($" 0 Total de compra é R${valor}");
}