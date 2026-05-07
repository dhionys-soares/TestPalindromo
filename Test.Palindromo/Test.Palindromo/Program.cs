
Console.WriteLine("Escreva uma palavra ou frase e verifique se é um palíndromo");
Console.WriteLine();

string? word = Console.ReadLine();

// Verifica se a palavra ou frase digitada é nula ou contém apenas espaço.
if (string.IsNullOrWhiteSpace(word))
{
    Console.WriteLine("A palavra ou frase não pode ser nula ou vazia. Por favor, tente novamente.");
    return; 
}

// Desenvolvi a solução através de 2 métodos: posso explicar os dois métodos.

// O método IsPalindromo contorna a exigência de NÃO utilização do método reverse.
var result = IsPalindromo(word);

// O método IsPalindromoUpdated é uma solução mais inteligente.
var resultUpdated = IsPalindromoUpdated(word);

// Verificação de resultado e retorno através de operador ternário para reduzir linhas de código.
Console.WriteLine(result == true && resultUpdated == true ? "É um Palindromo" : "Não é um Palindromo");

bool IsPalindromo(string testWord)
{
    var test = testWord.Replace(" ", "").ToLower();
    string testwordreversed = string.Empty;
    
    for (int i = test.Length - 1; i >= 0; i--)
    {
        testwordreversed += test[i];
    }
    
    if (test == testwordreversed)
                return true;
    
    return false;
}

bool IsPalindromoUpdated(string testWord)
{
    testWord = testWord.Replace(" ", "").ToLower();

    int start = 0;
    int end = testWord.Length - 1;

    while (start < end)
    {
        if (testWord[start] != testWord[end])
            return false;

        start++;
        end--;
    }

    return true;
}