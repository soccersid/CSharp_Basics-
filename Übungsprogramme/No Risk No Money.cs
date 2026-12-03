using System;
using System.Linq;
using System.Threading;

namespace Würfelspiel
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Willkommen zu No Risk no Money\nRegeln:\n1-4 Spieler\nRundenanzahl variabel\nWenn dieselbe Zahl erneut kein Cash\n");
            Console.WriteLine("Wieviele Spieler seit ihr?");
            byte maxspieler;
            byte.TryParse(Console.ReadLine(), out maxspieler);
            if (maxspieler > 4 || maxspieler < 1)
                maxspieler = 4;
            Console.WriteLine("Wieviele Runden werdet ihr spielen?");
            byte maxrounds;
            byte.TryParse(Console.ReadLine(), out maxrounds);
            if (maxrounds > 10 || maxrounds < 1)
                maxrounds = 10;
            Random Würfel = new Random();
            int dice = 0;
            char antwort;
            byte punkte = 0;
            int[] rdpoints = { 0, 0, 0, 0 }; // Speichert die Gesamtpunkte aller 4 Spieler über alle Runden
            for (int runden = 1; runden <= maxrounds; runden++) //Runden-Schleife initieren
            {
                Console.WriteLine($"\n------------- Es beginnt Runde {runden} von {maxrounds} ---------------\n");
                punkte = 0; //Werte resetten
                int[] mppunkt = { 0, 0, 0, 0 };
                Boolean[] zahlen = {false, false, false ,false ,false, false}; // Merkt sich, welche Zahlen (1-6) in dieser Runde schon gewürfelt wurden
                for (int spieler = 1; spieler <= maxspieler; spieler++) //Spieler-Schleife starten
                {
                    if (spieler == 1) //Echten Spieler abfragen
                    {
                        while (true)
                        {
                            for (int i = 0; i < 10; i++) // 10 Frames der Animation
                            {
                                Console.Clear();
                                dice = Würfel.Next(1, 7); // Zufälliger Wurf
                                
                                // Hier wird der ASCII-Würfel gezeichnet
                                if (dice == 1) 
                                    Console.WriteLine("+-------+\n|       |\n|   o   |\n|       |\n+-------+");
                                else if (dice == 2)
                                    Console.WriteLine("+-------+\n| o     |\n|       |\n|     o |\n+-------+");
                                else if (dice == 3)
                                    Console.WriteLine("+-------+\n| o     |\n|   o   |\n|     o |\n+-------+");
                                else if (dice == 4)
                                    Console.WriteLine("+-------+\n| o   o |\n|       |\n| o   o |\n+-------+");
                                else if (dice == 5)
                                    Console.WriteLine("+-------+\n| o   o |\n|   o   |\n| o   o |\n+-------+");
                                else if (dice == 6)
                                    Console.WriteLine("+-------+\n| o   o |\n| o   o |\n| o   o |\n+-------+");    
                                Thread.Sleep(200); // Kurz warten, damit das Auge es sieht
                            }
                            //dice = Würfel.Next(1, 7);
                            Console.WriteLine($"Die gewürfelte Zahl ist: {dice}");
                            if (zahlen[dice - 1] == true) // Prüft, ob die Zahl schon einmal gewürfelt wurde (Pech gehabt)
                            {
                                Console.WriteLine($"\nDu hast die Runde verloren. Die {dice} hattest du bereits gewürfelt.");
                                Console.WriteLine($"Wärst du nicht so Risikobehaftet hättest du {punkte} Punkte gemacht\n");
                                punkte = 0;
                                break;
                            }
                            else
                            {
                                punkte ++;
                            }
                            zahlen[dice-1] = true; // Markiert die aktuelle Zahl als verbraucht
                            for (int i = 0; i < 6; i++)
                            {
                                if (zahlen[i] == true)
                                    Console.Write("[X]");
                                else
                                    Console.Write($"[{i + 1}]");
                            }
                            Console.WriteLine(); //Zeilenumbruch
                            Console.Write("Wollen sie erneut spielen? Antworten Sie mit anykey oder n: ");
                            char.TryParse(Console.ReadLine(), out antwort);
                            antwort = Char.ToLower(antwort); // Macht aus einem großen 'N' ein kleines 'n'
                            if (antwort == 'n')
                            {
                                Console.WriteLine("Sie haben sich zurückgezogen");
                                Console.WriteLine($"Sie haben {punkte} Punkte erzielt");
                                break;
                            }
                            //else
                            //Console.WriteLine("Here we go again: \n");
                        }
                        mppunkt[spieler - 1] = punkte; //Vergibt die Punkte im Array
                    }
                    

                    //Bot-Version
                    if (spieler > 1)
                    {
                        punkte = 0;
                        Array.Clear(zahlen, 0, zahlen.Length); // Setzt das Zahlen-Array für den nächsten Bot wieder auf false
                        while (true)
                        {
                            dice = Würfel.Next(1, 7);
                            if (zahlen[dice - 1] == true)
                            {
                                punkte = 0;
                                break;
                            }
                            else
                                punkte++;
                            zahlen[dice - 1] = true;
                            if ((spieler == 2 && punkte == 3) || (spieler == 3 && punkte == 2)) // Bots hören bei einer bestimmten Punktzahl auf
                            {
                                break;
                            }
                                
                            else if ((spieler == 4) && (Würfel.Next(1, 11) >= 8))
                            {
                                break;
                            }
                        }
                        mppunkt[spieler - 1] = punkte; //Vergibt die Punkte im Array
                    }
                }
    
                //Ausgabe Punkte in der Runde
                Console.WriteLine("Ergebnisse der Runde:");
                Console.WriteLine($"Du: {mppunkt[0]}");
                for (int j = 1; j < maxspieler; j++)
                {
                    Console.WriteLine($"Spieler{j+1}: {mppunkt[j]}");
                }
                
                //Ausgabe Gesamtpunkte
                Console.WriteLine("Gesamtergebnis");
                rdpoints[0] += mppunkt[0]; // Addiert die Punkte der aktuellen Runde zu den Gesamtpunkten des Menschen
                Console.WriteLine($"Du: {rdpoints[0]}");
                for (int players = 1; players <= (maxspieler - 1); players++)
                {
                    rdpoints[players] += mppunkt[players];
                    Console.WriteLine($"Player {players+1}: {rdpoints[players]}");
                }
            }
            //Gewinnfestellung
            if (Array.IndexOf(rdpoints, rdpoints.Max()) == 0) // Prüft, ob der Mensch (Index 0) die höchste Punktzahl (Max) hat
                Console.WriteLine($"\nDu hast mit {rdpoints.Max()} Endpunkten gewonnen");
            else
                Console.WriteLine($"\nSpieler {Array.IndexOf(rdpoints, rdpoints.Max())+1} hat gesiegt") ;
        }
    }
}