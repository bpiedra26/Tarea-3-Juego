string palabra = "casa";
char[] palabraOculta = new char[palabra.Length];

int intentos = 5;
bool gano = false;

// Llenar la palabra oculta con asteriscos
for (int i = 0; i < palabra.Length; i++)
{
    palabraOculta[i] = '*';
}

Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("Juego: Adivine la palabra");

while (intentos > 0 && gano == false)
{
    Console.WriteLine();
    Console.Write("Palabra: ");

    for (int i = 0; i < palabraOculta.Length; i++)
    {
        Console.Write(palabraOculta[i] + " ");
    }

    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.White;
    Console.Write("Ingrese una letra: ");
    char letra = Convert.ToChar(Console.ReadLine());

    bool encontro = false;

    for (int i = 0; i < palabra.Length; i++)
    {
        if (palabra[i] == letra)
        {
            palabraOculta[i] = letra;
            encontro = true;
        }
    }

    if (encontro == false)
    {
        intentos--;
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Letra incorrecta. Intentos restantes: " + intentos);
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Letra correcta.");
    }

    gano = true;

    for (int i = 0; i < palabraOculta.Length; i++)
    {
        if (palabraOculta[i] == '*')
        {
            gano = false;
        }
    }
}

Console.WriteLine();

if (gano == true)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Felicidades, adivinó la palabra: " + palabra);
}
else
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Perdió. La palabra era: " + palabra);
}

Console.ForegroundColor = ConsoleColor.White; 