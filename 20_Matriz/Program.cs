// Matriz
string[,] dados = {
    {"Ralf", "Curitiba"},
    {"Juliana", "Campinas"},
    {"Cleber", "Joinville"},
    {"Marcela", "Londrina"}
};

// Exibir dados através da posição (linha e coluna) - O retorno será Ralf
//Console.WriteLine(dados[0,0]);

// Exibir dados através de um laço de repetição
foreach(string dado in dados)
{
    Console.WriteLine(dado);
}