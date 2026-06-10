using LE_02_04.Controller;

namespace LE_02_04.View;

public class Menu

{
    public class RatselMenu
    {
        public static void Start()
        {
            Console.WriteLine("==================================================");
            Console.WriteLine("Willkommen beim Rätsel-Spiel!");
            Console.WriteLine("Löse verschiedene Rätsel, um Punkte zu sammeln.");
            Console.WriteLine("==================================================");
            Console.WriteLine();

            while (true)
            {
                Console.WriteLine("Wähle eine Kategorie:");
                Console.WriteLine("1. Mathematische Rätsel (Einfache Berechnungen)");
                Console.WriteLine("2. Logische Rätsel (Logikaufgaben)");
                Console.WriteLine("3. Punktestand anzeigen");
                Console.WriteLine("4. Spiel beenden");
                Console.WriteLine();
                Console.WriteLine("Kategorie wählen.");

                string input = Console.ReadKey(true).KeyChar.ToString();
                Console.WriteLine();

                if (int.TryParse(input, out int userInput))
                {
                    switch (userInput)
                    {
                        case 1:
                            Console.WriteLine("Mathematische Rätsel ausgewählt.\n");
                            MathRidle.StartMathRidle();
                            break;
                        case 2:
                            Console.WriteLine("Logische Rätsel ausgewählt.\n");
                            LogicRidle.StartLogicRidle();
                            break;
                        case 3:
                            PointHandler.DisplayPoints();
                            break;
                        case 4:
                            Console.WriteLine("Das Spiel wird beendet. Auf Wiedersehen!");
                            return;
                        default:
                            Console.WriteLine("Fehler: Ungültige Auswahl!");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Bitte geben Sie eine gültige Zahl ein.");
                }
            }
        }
    }
}
