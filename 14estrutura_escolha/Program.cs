// Variáveis
string linguagem = " Css ";

// // Estrutura de escolha 
// switch (linguagem)
// {
//     case "HTML":
//         Console.WriteLine("Linguagem de marcação. ");
//         break;

//     case "CSS":
//         Console.WriteLine("Linguagem de estilos.  ");
//         break;

//     case "C#":
//         Console.WriteLine("Linguagem de progração. ");
//         break;

//     default:
//         Console.WriteLine("Linguagem desconhecida. ");
//         break;
// }

// Expressão switch

string retorno = linguagem switch
{
    " Html " => "Linguagem de marcação ",
    " Css " => "Linguagem de estilo ",
    " C# " => "Linguagem de marcação ",
    _ => "Linguagem desconhecida ",
};

Console.WriteLine(retorno);
