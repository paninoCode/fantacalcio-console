
//Author: @Panino
//Data commit: 14 ottobre 2021

using System;
using System.IO;
using System.Diagnostics;

//Consegna: Creare il gioco del fantacalcio in C# Console.

/*/

/* DA FARE:
 * - Commentare il codice
 * - Trasformare alcune parti di codice ripetute in funzioni (Console...Color e Console.CursorVisible)
 * - Sistema di apertura e creazione dei file
 */

/*
        ISTRUZIONI PER L'AVVIO: Spostare la cartella .Fantacalcio in %appdata%
        
        RIGUARDO AL FILE 0_copia:
         Il file 0_copia è un backup della cartella 0
         Se la cartella 0 viene eliminata basta copiare e rinominare quella 0_copia
         Se viene persa anche la cartella 0_copia bisogna ri-clonare la repository
 */

namespace Fantacalcio
{
    class Fantaclacio
    {
        static void Main(string[] args)
        {
            Console.CursorVisible = false;
            Console.Title = "Attendere...";
            ClearConsole();

            if (args.Length == 2)
            {
                MainPartecipante(args);
            }
            else
            {
                MainGestore();
            }

            Console.ReadLine();
        }

        static void ClearConsole()
        {
            Console.BackgroundColor = ConsoleColor.Gray;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Clear();
            Console.WriteLine(" Fantacalcio Console Versione 0.0.1");
            Console.WriteLine("  ______          _                  _      _       ");
            Console.WriteLine(" |  ____|        | |                | |    (_)      ");
            Console.WriteLine(" | |__ __ _ _ __ | |_ __ _  ___ __ _| | ___ _  ___  ");
            Console.WriteLine(" |  __/ _` | '_ \\| __/ _` |/ __/ _` | |/ __| |/ _ \\");
            Console.WriteLine(" | | | (_| | | | | || (_| | (_| (_| | | (__| | (_) |");
            Console.WriteLine(" |_|  \\__,_|_| |_|\\__\\__,_|\\___\\__,_|_|\\___|_|\\___/");
            Console.WriteLine(" ===================================================");
            //===================================================
        }

        static void MainGestore()
        {
            Console.Title = "Gestore - Fantacalcio";

            int selectedSave = 0;
            string returnedAction = "";
            do
            {
                switch (returnedAction)
                {
                    case "p":
                        selectedSave++;
                        if (selectedSave > 3 || selectedSave < 0)
                            selectedSave = 0;
                        break;
                    case "r":
                        RinominaSalvataggio(selectedSave);
                        break;
                    case "e":
                        EliminaSalvataggio(selectedSave);
                        break;
                }
                ClearConsole();
                returnedAction = GestoreSelezioneSalvataggio(selectedSave);
            }
            while (returnedAction != "s");

            Console.ReadLine();
            //need one of these for each additional console window
            ProcessStartInfo p_info = new ProcessStartInfo();
            p_info.UseShellExecute = true;
            p_info.CreateNoWindow = false;
            p_info.WindowStyle = ProcessWindowStyle.Normal;
            p_info.Arguments = "/partecipante /provanome";
            p_info.FileName = "Fantacalcio.exe";
            Process.Start(p_info);
        }

        static string GestoreSelezioneSalvataggio(int selectedSave)
        {
            Console.WriteLine(" Per iniziare scegli un salvataggio");
            Console.WriteLine(" [P] Muovi cursore  | [S] Seleziona");
            Console.WriteLine(" [E] Elimina        | [R] Rinomina \n");
            string[] saveNames = new string[]{"Salvataggio vuoto 1", "Salvataggio vuoto 2", "Salvataggio vuoto 3", "Salvataggio vuoto 4"};
            for (int i = 0; i < 4; i++)
            {
                string valoreControllo = ControllaEsistenza(i);
                if (valoreControllo != "-1")
                {
                    saveNames[i] = valoreControllo;
                }
            }
            saveNames[selectedSave] = saveNames[selectedSave].Insert(0, "> ");
            foreach(string name in saveNames)
            {
                PrintBox(name);
            }
            Console.WriteLine(" [H] Ricarica");
            char usedKey;
            do
            {
                usedKey = Console.ReadKey(true).KeyChar;
            }
            while (usedKey != 'p' && usedKey != 's' && usedKey != 'e' && usedKey != 'r' && usedKey != 'h');
            return Convert.ToString(usedKey);
        }

        static void CaricaSalvataggio(int numeroSalvataggio)
        {
            
        }

        static string ControllaEsistenza(int numeroSalvataggio)
        {
            string directorySalvataggio = Path.Join(Environment.ExpandEnvironmentVariables("%appdata%"), ".Fantacalcio", Convert.ToString(numeroSalvataggio));
            try
            {
                if (Directory.Exists(directorySalvataggio))
                {
                    if (!File.Exists(Path.Join(directorySalvataggio, "giocatori.txt")))
                        return "ERRORE!";
                    if (!File.Exists(Path.Join(directorySalvataggio, "partecipanti.txt")))
                        return "ERORRE!";
                    if (!File.Exists(Path.Join(directorySalvataggio, "datipartite.txt")))
                        return "ERRORE!";
                    if (!File.Exists(Path.Join(directorySalvataggio, "salvataggio.txt")))
                        return "ERRORE!";
                }
                else
                {
                    return "-1";
                }
                string nomeSalvataggio = File.ReadAllLines(Path.Join(directorySalvataggio, "salvataggio.txt"))[0];
                return nomeSalvataggio;
            }
            catch
            {
                return "ERRORE!";
            }
        }

        static bool RinominaSalvataggio(int numeroSalvataggio)
        {
            string directorySalvataggio = Path.Join(Environment.ExpandEnvironmentVariables("%appdata%"), ".Fantacalcio", Convert.ToString(numeroSalvataggio));
            try
            {
                string[] datiSalvataggio = File.ReadAllLines(Path.Join(directorySalvataggio, "salvataggio.txt"));
                ClearConsole();
                Console.WriteLine(" Inserisci un nome per il salvataggio numero " + (numeroSalvataggio + 1));
                string valoreControllo = ControllaEsistenza(numeroSalvataggio);
                if (valoreControllo != "-1" && valoreControllo != "ERRORE!")
                    Console.WriteLine(" (Il nome attuale è {0})", valoreControllo);
                Console.CursorVisible = true;
                Console.Write("\n   > ");
                Console.CursorVisible = false;
                datiSalvataggio[0] = Console.ReadLine();
                File.WriteAllLines(Path.Join(directorySalvataggio, "salvataggio.txt"), datiSalvataggio);
            }
            catch
            {
                return false;
            }
            return true;
        }

        static bool EliminaSalvataggio(int numeroSalvataggio)
        {
            string directorySalvataggio = Path.Join(Environment.ExpandEnvironmentVariables("%appdata%"), ".Fantacalcio", Convert.ToString(numeroSalvataggio));
            try
            {
                ClearConsole();
                Console.WriteLine(" Stai per eliminare il salvataggio numero " + (numeroSalvataggio + 1) + "\n");
                string valoreControllo = ControllaEsistenza(numeroSalvataggio);
                if (valoreControllo == "-1")
                {
                    Console.WriteLine(" Stai cercando di eliminare un salvataggio non esistente, GG Bro. \n");
                    Console.WriteLine(" Premere un tasto qualsiasi per continuare...");
                    Console.ReadKey();
                    return false;
                }
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(" Sei sicuro di quello che stai facendo? \n Scrivi CONFERMA per procedere. (lascia vuoto per annullare l'operazione)");
                Console.ForegroundColor = ConsoleColor.Black;
                Console.CursorVisible = true;
                Console.Write("\n   > ");
                Console.CursorVisible = false;
                if (Console.ReadLine() == "CONFERMA")
                {
                    string[] filesToDelete = new string[]{ "datipartite.txt", "giocatori.txt", "partecipanti.txt", "salvataggio.txt"};
                    foreach(string file in filesToDelete)
                    {
                        File.Delete(Path.Join(directorySalvataggio, file));
                    }
                    Directory.Delete(directorySalvataggio);
                }
            }
            catch
            {
                return false;
            }
            return true;
        }

        static void PrintBox(string testo)
        {
            string decorazioneSuperiore = " ╔";
            for (int i = testo.Length + 2; i > 0; i--)
            {
                decorazioneSuperiore += "═";
            }
            decorazioneSuperiore += "╗";

            string decorazioneInferiore = " ╚";
            for (int i = testo.Length + 2; i > 0; i--)
            {
                decorazioneInferiore += "═";
            }
            decorazioneInferiore += "╝";

            Console.WriteLine(decorazioneSuperiore);
            Console.WriteLine(" ║ " + testo + " ║");
            Console.WriteLine(decorazioneInferiore);
        }

        static void MainPartecipante(string[] args)
        {
            //Arg 1 = Ruolo
            //Arg 2 = Nome
            if (args[0] == "/partecipante")
            {
                Console.Title = args[1].Replace("/", "") + " - Fantacalcio";
            }
        }
    }
}
