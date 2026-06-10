using System;

namespace LE_02_04.Controller
{
    public class LogicRidle
    {
        public static void StartLogicRidle()
        {
            Console.WriteLine("Logisches Rätsel wird gestartet...");
            Console.WriteLine();

            string[] riddles = {
                "Welches Wort wird im Wörterbuch immer falsch geschrieben?",
                "Ein Vater hat 4 Töchter. Jede Tochter hat einen Bruder. Wie viele Kinder hat der Vater insgesamt?",
                "Was hat Tasten, kann aber keine Türen öffnen?",
                "Je mehr man davon wegnimmt, desto größer wird es. Was ist es?"
            };

            string[] answers = { 
                "Falsch",
                "5",      
                "Klavier",
                "Loch"
            };
        
            Random rnd = new Random();
            int index = rnd.Next(0, riddles.Length);
        
            Console.WriteLine(riddles[index]);
            Console.Write("Antwort: ");
            string answer = Console.ReadLine();

            if (answer.Trim().Equals(answers[index], StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Das war richtig!\n");
                PointHandler.AddPoints();
            }
            else
            {
                Console.WriteLine($"Das war falsch! Die richtige Antwort ist: {answers[index]}\n");
                PointHandler.SubtractPoints();
            }
        }
    }
}