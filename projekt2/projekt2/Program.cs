using System;

class Kalkulator
{
    static void Main()
    {
        Console.WriteLine("Podaj pierwszą liczbę:");
        double liczba1 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Podaj operator (+, -, *, /):");
        char operacja = Convert.ToChar(Console.ReadLine());

        Console.WriteLine("Podaj drugą liczbę:");
        double liczba2 = Convert.ToDouble(Console.ReadLine());

        double wynik;

        switch (operacja)
        {
            case '+':
                wynik = liczba1 + liczba2;
                Console.WriteLine($"Wynik: {wynik}");
                break;
            case '-':
                wynik = liczba1 - liczba2;
                Console.WriteLine($"Wynik: {wynik}");
                break;
            case '*':
                wynik = liczba1 * liczba2;
                Console.WriteLine($"Wynik: {wynik}");
                break;
            case '/':
                if (liczba2 != 0)
                {
                    wynik = liczba1 / liczba2;
                    Console.WriteLine($"Wynik: {wynik}");
                }
                else
                {
                    Console.WriteLine("Błąd: Nie można dzielić przez zero.");
                }
                break;
            default:
                Console.WriteLine("Nieznany operator.");
                break;
        }
    }
}
