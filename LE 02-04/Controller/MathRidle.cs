using System;
using System.Globalization;

namespace LE_02_04.Controller
{
    public class MathRidle
    {
        public static void StartMathRidle()
        {
            // Instanz für Zufallszahlen erstellen
            Random random = new Random();

            // Zufällige Zahlen zwischen 1 und 20 generieren
            int number_1 = random.Next(1, 21); 
            int number_2 = random.Next(1, 21);

            // Operatoren-Array definieren
            string[] operators = { "+", "-", "*", "/" };
            
            // Zufälligen Operator aus dem Array auswählen (Index 0 bis 3)
            string chosenOperator = operators[random.Next(0, operators.Length)];

            // Test-Ausgabe, um zu sehen, ob es klappt
            Console.WriteLine($"Die Aufgabe lautet: {number_1} {chosenOperator} {number_2}");
            
            double result = 0;

            switch (chosenOperator)
            {
                case "+":
                    result = number_1 + number_2;
                    break;
                case "-":
                    result = number_1 - number_2;
                    break;
                case "*":
                    result = number_1 * number_2;
                    break;
                case "/":
                    // (double) sorgt dafür, dass mit Nachkommastellen gerechnet wird
                    result = (double)number_1 / number_2;
                    break;
            }

            Console.Write("Geben Sie Ihr Ergebnis ein: ");
            string input = Console.ReadLine();

            if (double.TryParse(input.Replace(',', '.'), CultureInfo.InvariantCulture, out double userResult))
            {
                // Math.Round verhindert Rundungsfehler bei der Division auf z.B. 2 Nachkommastellen
                if (Math.Round(userResult, 2) == Math.Round(result, 2))
                {
                    Console.WriteLine("Das ist richtig!\n");
                    PointHandler.AddPoints();
                }
                else
                {
                    Console.WriteLine($"Leider falsch. Das richtige Ergebnis war: {Math.Round(result, 2)}\n");
                    PointHandler.SubtractPoints();
                }
            }
            else
            {
                Console.WriteLine("Bitte geben Sie eine gültige Zahl ein.\n");
            }
        }
    }
}