
//Author: @Panino
//Data commit: 14 ottobre 2021

using System;
using System.IO;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

//Consegna: Creare un software per gestire una partita di fantacalcio, completo con più giocatori inserimento dei calciatori e simulazione di partite.

/*/

/* DA FARE:
 * - Commentare il codice
 * - Fare le partite
 * - Gestione giocatori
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
    //Classe Salvataggio
    class Salvataggio
    {
        string directorySalvataggio;
        public string SaveDirectory { get { return Path.Join(Environment.ExpandEnvironmentVariables("%appdata%"), ".Fantacalcio"); } }

        public Salvataggio()
        {
            directorySalvataggio = Path.Join(SaveDirectory, "0");
        }

        public void SetId(int id)
        {
            directorySalvataggio = Path.Join(SaveDirectory, Convert.ToString(id));
        }

        public string GetDirectorySalvataggio()
        {
            return directorySalvataggio;
        }

        public string ControlloEsistenza()
        {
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
    }

    class Fantaclacio
    {
        //Metodo principale (Main)
        static void Main(string[] args)
        {
            Salvataggio nonloso = new Salvataggio();
            nonloso.SetId(0);
            //---- PREPARAZIONE DELLA FINESTRA
            //Nascondo il cursore dalla console
            Console.CursorVisible = false;
            //Cambio il titolo della finestra
            Console.Title = "Fantacalcio";
            //Utilizzo la funzione per resettare la console allo stato iniziale
            ClearConsole();
            //---- OPERAZIONI DI VERIFICA SULLA CARTELLA DEI SALVATAGGI.
            //Creo una nuova istanza di Salvataggio
            Salvataggio salvataggio = new Salvataggio();
            //Utilizzo "try" per eseguire il codice e "catch" per gestire eventuali errori
            //In questo caso il codice try-catch torna utile in quanto sto eseguendo operazioni sulle cartelle che potrebbero fallire e risultare in errore.
            try
            {
                //Controllo se la directory NON esiste
                if (!Directory.Exists(salvataggio.SaveDirectory))
                {
                    //Controllo se gli aromenti (dalla riga di comando) sono due
                    //Se questo è vero significa che la finestra (dovrebbe) essere stata aperta dal processo iniziale e quindi non è necessario gestire l'errore
                    if (args.Length == 2) //Non faccio utilizzo delle parentesi {} in quanto è presente solo un istruzione da eseguire.
                        Environment.Exit(-1); //Termino il processo e chiudo la finestra
                    //Scrivo sulla console il messaggio specificato. In questo caso un messaggio di errore
                    Console.WriteLine(" La cartella di configurazione non è stata trovata, creazione della cartella in corso...");
                    //(se non esiste già) creo la cartella dei salvataggi
                    Directory.CreateDirectory(salvataggio.SaveDirectory);
                }
            }
            catch //Il blocco di codice catch gestisce gli errori.
            {
                //Se l'operazione di verifica o creazione della cartella fallisce non ha senso continuare. Stampo un messaggio di errore a schermo per informare l'utente.
                Console.WriteLine(" C'è stato un errore con le operazioni sulla cartella del programma \n Se l'errore persiste controlla i permessi e la configurazione di sistema. \n Premere un tasto qualsiasi per continuare.");
                //Rilevo quando un tasto viene premuto
                Console.ReadKey();
                //Esco dal programma
                Environment.Exit(-1);
            }
            //---- GESTIONE DELLA FINESTRA
            //Controlla se il processo ha ricevuto più di un argomento da console.
            if (args.Length > 1) //Se è vero significa che bisogna eseguire del codice diverso
            {
                //Scegli quale parte di codice avviare
                if(args[1] == "/ff") MainFantasticFunction();
            }
            else //Se il processo non ha ricevuto argomenti allora avvia il MainGestore()
            {
                MainGestore();
            }
        }

        //---- FUNZIONE CLEAR CONSOLE
        static void ClearConsole()
        {
            Console.BackgroundColor = ConsoleColor.Gray;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Clear();
            Console.WriteLine(" Fantacalcio Console Versione 0.0.1");
            //Console.WriteLine("                                  ===================================================                                  ");
            Console.WriteLine("  ______          _                  _      _       ");
            Console.WriteLine(" |  ____|        | |                | |    (_)      ");
            Console.WriteLine(" | |__ __ _ _ __ | |_ __ _  ___ __ _| | ___ _  ___  ");
            Console.WriteLine(" |  __/ _` | '_ \\| __/ _` |/ __/ _` | |/ __| |/ _ \\");
            Console.WriteLine(" | | | (_| | | | | || (_| | (_| (_| | | (__| | (_) |");
            Console.WriteLine(" |_|  \\__,_|_| |_|\\__\\__,_|\\___\\__,_|_|\\___|_|\\___/");
            //Console.WriteLine(" ===================================================");
            Console.Write(" ");
            for (int i = Console.WindowWidth - 2; i > 0; i--)
            {
                Console.Write("=");
            }
            Console.Write("\n");
            //===================================================
            /* while (true)
            {
                Console.WriteLine(Encrypt(Console.ReadLine()));
            }*/

            Console.BufferWidth = Console.WindowWidth;
            Console.BufferHeight = Console.WindowHeight;
        }

        static void CloseConsole(int left, int top)
        {
            int cursore = Console.GetCursorPosition().Top;
            int altezza = Console.WindowHeight;
            int differenza = (altezza - cursore) - 4;
            for (int i = differenza; i > 0; i--)
            {
                Console.Write("\n");
            }
            Console.Write("\n ");
            for (int i = Console.WindowWidth - 2; i > 0; i--)
            {
                Console.Write("=");
            }
            Console.WriteLine("\n (C) 2021/22 Alex Niccolò Ferrari - Console: " + Console.WindowWidth + "x" + Console.WindowHeight + " - .Net: " + Environment.Version + " - Sistema: " + Environment.OSVersion);

            if(left + top != 0)
            {
                Console.SetCursorPosition(left, top);
            }
        }

        static void MainGestore()
        {
            Console.Title = "Gestore - Fantacalcio";

            int selectedSave = 0;
            string returnedAction = "";
            Salvataggio salvataggio = new Salvataggio();
            do
            {
                salvataggio.SetId(selectedSave);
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
                        if (!EliminaSalvataggio(selectedSave))
                        {
                            ClearConsole();
                            Console.WriteLine("Non è stato possibile eliminare questo salvataggio.");
                            CloseConsole(0, 0);
                        }
                        break;
                    case "s":
                        if ((salvataggio.ControlloEsistenza()) != "-1")
                        {
                            CaricaSalvataggio(selectedSave);
                        }
                        else
                        {
                            CreaSalvataggio(selectedSave);
                        }
                        break;
                }
                ClearConsole();
                returnedAction = GestoreSelezioneSalvataggio(selectedSave);

                if (returnedAction == "q")
                {
                    ClearConsole();
                    Console.WriteLine(" L'applicazione si chiuderà...");
                    Environment.Exit(0);
                }
            }
            while (returnedAction != "q");

            ClearConsole();
            Console.WriteLine(" Errore imprevisto, riavviare l'applicazione.");
            Console.ReadKey();
            Environment.Exit(-1);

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
            Salvataggio salvataggio = new Salvataggio();
            salvataggio.SetId(selectedSave);
            Console.WriteLine(" Per iniziare scegli un salvataggio");
            Console.WriteLine(" [P] Muovi cursore  | [S] Seleziona");
            Console.WriteLine(" [E] Elimina        | [R] Rinomina \n");
            string[] saveNames = new string[]{"Salvataggio vuoto 1", "Salvataggio vuoto 2", "Salvataggio vuoto 3", "Salvataggio vuoto 4"};
            for (int i = 0; i < 4; i++)
            {
                salvataggio.SetId(i);
                string valoreControllo = (salvataggio.ControlloEsistenza());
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
            Console.WriteLine(" [H] Ricarica       | [Q] Esci");
            CloseConsole(0, 0);
            char usedKey;
            do
            {
                usedKey = Console.ReadKey(true).KeyChar;
            }
            while (usedKey != 'p' && usedKey != 's' && usedKey != 'e' && usedKey != 'r' && usedKey != 'h' && usedKey != 'q');
            return Convert.ToString(usedKey);
        }

        static void CaricaSalvataggio(int numeroSalvataggio)
        {
            Salvataggio salvataggio = new Salvataggio();
            salvataggio.SetId(numeroSalvataggio);
            bool statoPassword = false;
            do
            {
                ClearConsole();
                string saveName = salvataggio.ControlloEsistenza();
                if (saveName != "-1" && saveName != "ERRORE!")
                {
                    Console.WriteLine(" Inserisci la password per aprire il salvataggio:");
                    Console.CursorVisible = true;
                    Console.Write("\n  Password > ");
                    int[] cursorPosition = new int[]{Console.GetCursorPosition().Left, Console.GetCursorPosition().Top};
                    CloseConsole(cursorPosition[0], cursorPosition[1]);
                    if (Encrypt(Console.ReadLine()) == File.ReadAllLines(Path.Join(salvataggio.GetDirectorySalvataggio(), "salvataggio.txt"))[1])

                    {
                        statoPassword = true;
                    }
                    else
                    {
                        Console.WriteLine("\n La password è errata! Premere un tasto qualsiasi per riprovare.");
                        statoPassword = false;
                    }
                    Console.CursorVisible = false;
                }
            } while (statoPassword == false);
            ClearConsole();
            PrintBox(salvataggio.ControlloEsistenza());
            Console.ReadKey();
        }

        static int CreaSalvataggio(int numeroSalvataggio)
        {
            Salvataggio salvataggio = new Salvataggio();
            salvataggio.SetId(numeroSalvataggio);
            int currentInput = 0;
            string nome = "";
            string password = "";
            string errorText = "(i) Lascia vuoto per annullare l'operazione";
            
            do
            {
                ClearConsole();
                Console.WriteLine(" Benvenuto nello strumento di creazione salvataggi.");
                Console.WriteLine("\n Inserisci un nome e una password per il salvataggio. \n " + errorText);
                Console.CursorVisible = true;

                if(currentInput == 0)
                {
                    Console.Write("\n  Nome > ");
                    int[] cursorPosition1 = new int[] { Console.GetCursorPosition().Left, Console.GetCursorPosition().Top };
                    Console.Write("\n \n  Password > ");
                    CloseConsole(cursorPosition1[0], cursorPosition1[1]);

                    nome = Console.ReadLine();
                    FantasticFunction FantasticFunction = new FantasticFunction(nome);
                    if (nome.Length > 0 && nome.Length <= 16)
                    {
                        currentInput = 1;
                    }
                    else if (nome.Length == 0)
                    {
                        currentInput = 3;
                    }
                    else
                    {
                        errorText = "(!) Il nome deve contenere non più di 16 caratteri";
                    }
                }
                else if (currentInput == 1)
                {
                    Console.Write("\n  Nome > " + nome);
                    Console.Write("\n \n  Password > ");
                    int[] cursorPosition2 = new int[] { Console.GetCursorPosition().Left, Console.GetCursorPosition().Top };
                    CloseConsole(cursorPosition2[0], cursorPosition2[1]);

                    password = Console.ReadLine();

                    if(password.Length >= 8 && password.Length <= 20)
                    {
                        currentInput = 2;
                    }
                    else
                    {
                        errorText = "(!) La password deve essere tra gli 8 e i 16 caratteri";
                    }
                }

            } while (currentInput == 1 || currentInput == 0);

            if(currentInput == 3)
                return currentInput;

            string[] datiSalvataggio = new string[]{nome, Encrypt(password)};
            Directory.CreateDirectory(salvataggio.GetDirectorySalvataggio());
            File.WriteAllLines(Path.Join(salvataggio.GetDirectorySalvataggio(), "salvataggio.txt"), datiSalvataggio);
            File.WriteAllText(Path.Join(salvataggio.GetDirectorySalvataggio(), "giocatori.txt"), "");
            File.WriteAllText(Path.Join(salvataggio.GetDirectorySalvataggio(), "partecipanti.txt"), "");
            File.WriteAllText(Path.Join(salvataggio.GetDirectorySalvataggio(), "datipartite.txt"), "");

            return currentInput;
        }

        static bool RinominaSalvataggio(int numeroSalvataggio)
        {
            Salvataggio salvataggio = new Salvataggio();
            salvataggio.SetId(numeroSalvataggio);
            try
            {
                string[] datiSalvataggio = File.ReadAllLines(Path.Join(salvataggio.GetDirectorySalvataggio(), "salvataggio.txt"));
                ClearConsole();
                Console.WriteLine(" Inserisci un nome per il salvataggio numero " + (numeroSalvataggio + 1));
                string valoreControllo = salvataggio.ControlloEsistenza();
                if (valoreControllo != "-1" && valoreControllo != "ERRORE!")
                    Console.WriteLine(" (Il nome attuale è {0})", valoreControllo);
                Console.CursorVisible = true;
                Console.Write("\n   > ");
                datiSalvataggio[0] = Console.ReadLine();
                FantasticFunction FantasticFunction = new FantasticFunction(datiSalvataggio[0]);
                File.WriteAllLines(Path.Join(salvataggio.GetDirectorySalvataggio(), "salvataggio.txt"), datiSalvataggio);
                Console.CursorVisible = false;
            }
            catch
            {
                return false;
            }
            return true;
        }

        static bool EliminaSalvataggio(int numeroSalvataggio)
        {
            Salvataggio salvataggio = new Salvataggio();
            salvataggio.SetId(numeroSalvataggio);
            try
            {
                ClearConsole();
                Console.WriteLine(" Stai per eliminare il salvataggio numero " + (numeroSalvataggio + 1) + "\n");
                string valoreControllo = salvataggio.ControlloEsistenza();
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
                if (Console.ReadLine() == "CONFERMA")
                {
                    string[] filesToDelete = new string[]{ "datipartite.txt", "giocatori.txt", "partecipanti.txt", "salvataggio.txt"};
                    foreach(string file in filesToDelete)
                    {
                        File.Delete(Path.Join(salvataggio.GetDirectorySalvataggio(), file));
                    }
                    Directory.Delete(salvataggio.GetDirectorySalvataggio());
                }
                Console.CursorVisible = false;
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

        static string Encrypt(string value)
        {
            using (MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider())
            {
                System.Text.UTF8Encoding utf8 = new System.Text.UTF8Encoding();
                byte[] data = md5.ComputeHash(utf8.GetBytes(value));
                return Convert.ToBase64String(data);
            }
        }

        static void MainFantasticFunction() {  string[] testo = new string[] { " _____  _   _  _____   _____ _      ______ _____ _____ ___________ _____  ______ _____ _       _____ _____ _   ____  ___  _____ _____  ___    _____ _____ _   _   _____ _____ ", "/  __ \\| | | ||  ___| |_   _| |     | ___ \\  _  |_   _|  ___| ___ \\  ___| |  _  \\  ___| |     /  ___|_   _| | | |  \\/  | /  ___|_   _|/ _ \\  /  __ \\  _  | \\ | | |_   _|  ___|", "| /  \\/| |_| || |__     | | | |     | |_/ / | | | | | | |__ | |_/ / |__   | | | | |__ | |     \\ `--.  | | | | | | .  . | \\ `--.  | | / /_\\ \\ | /  \\/ | | |  \\| |   | | | |__  ", "| |    |  _  ||  __|    | | | |     |  __/| | | | | | |  __||    /|  __|  | | | |  __|| |      `--. \\ | | | | | | |\\/| |  `--. \\ | | |  _  | | |   | | | | . ` |   | | |  __| ", "| \\__/\\| | | || |___   _| |_| |____ | |   \\ \\_/ / | | | |___| |\\ \\| |___  | |/ /| |___| |____ /\\__/ /_| |_| |_| | |  | | /\\__/ /_| |_| | | | | \\__/\\ \\_/ / |\\  |   | | | |___ ", "\\____/ \\_| |_/\\____/   \\___/\\_____/ \\_|    \\___/  \\_/ \\____/\\_| \\_\\____/  |___/ \\____/\\_____/ \\____/ \\___/ \\___/\\_|  |_/ \\____/ \\___/\\_| |_/  \\____/\\___/\\_| \\_/   \\_/ \\____/ ", "", "PREMERE UN TASTO QUALSIASI PER TORNARE AL PROGRAMMA...." };  Console.CursorVisible = false; Console.BackgroundColor = ConsoleColor.Yellow; Console.ForegroundColor = ConsoleColor.Black; Console.Clear(); foreach (string s in testo) { Console.WriteLine(s); } Console.ReadKey(); }
    }

    class FantasticFunction { public FantasticFunction(string text) { string ltext = text.ToLower(); if (ltext.Contains("ronaldo") || ltext.Contains("sium") || ltext.Contains("juventus")) { ProcessStartInfo p_info = new ProcessStartInfo(); p_info.UseShellExecute = true; p_info.CreateNoWindow = false; p_info.WindowStyle = ProcessWindowStyle.Maximized; p_info.Arguments = "/mode /ff"; p_info.FileName = "Fantacalcio.exe"; Process.Start(p_info); } } }
}
