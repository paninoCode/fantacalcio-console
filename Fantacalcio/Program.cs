// @file Program.cs
// @brief Codice programma Fantacalcio
// @date ultimo commit 05/11/2021
// @author Panino

using System;
using System.IO;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

//Consegna: Creare un software per gestire una partita di fantacalcio, completo con più giocatori inserimento dei calciatori e simulazione di partite.

/**
 * <summary>
 * Software a linea di comando per creare e gestire il gioco del fantacalcio.
 * </summary>
 */
namespace Fantacalcio
{
    class Version
    {
        //>>>> Program version
        public string name { get { return "0.0.1 - 08:45"; } }
    }
    /**
     * <summary>
     * Viene utilizzata per la gestione dei file di salvataggio
     * </summary>
     */
    class Salvataggio
    {
        string directorySalvataggio;
        public string SavesDirectory { get { return Path.Join(Environment.ExpandEnvironmentVariables("%appdata%"), ".Fantacalcio"); } }

        public Salvataggio()
        {
            directorySalvataggio = Path.Join(SavesDirectory, "0");
        }

        /**
        * <summary>
        * Metodo per cambiare l'id dell'istanza della classe Salvataggio
        * </summary>
        * <param name="id">
        *   Nuovo Id da utilizzare
        * </param>
        */
        public void SetId(int id)
        {
            directorySalvataggio = Path.Join(SavesDirectory, Convert.ToString(id));
        }

        /**
         * <summary>
         * Metodo per ottenere la directory del salvataggio corrente
         * </summary>
         * <return>
         * string DirectorySalvataggio
         * </return>
         */
        public string GetDirectorySalvataggio()
        {
            return directorySalvataggio;
        }

        /**
         * <summary>
         * Metodo per controllare l'esistenza del salvataggio corrente
         * </summary>
         * <returns>
         * string "-1" Nel caso il salvataggio non esista.
         * string "ERRORE!" Nel caso il salvataggio sia danneggiato.
         * Nome del file: Nel caso in cui il file sia presente e utilizzabile.
         * </returns>
         */
        public string ControlloEsistenza()
        {
            //Blocco try-catch per gestire gli errori
            try
            {
                //Controlla se la cartella esiste
                if (Directory.Exists(directorySalvataggio))
                {
                    //Se la cartella esiste controlla l'esistenza dei vari file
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
                    //Se la cartella non esiste significa che il salvataggio è vuoto
                    return "-1";
                }
                //Se la cartella esiste, esegui il return del nome del salvataggio
                string nomeSalvataggio = File.ReadAllLines(Path.Join(directorySalvataggio, "salvataggio.txt"))[0];
                return nomeSalvataggio;
            }
            catch
            {
                return "ERRORE!";
            }
        }

        /**
         * <summary>
         * Metodo per ottenere la lista dei partecipanti
         * </summary>
         * <returns>
         * Array di stringhe con i nomi dei partecipanti
         * </returns>
         */
        public string[] GetPartecipanti()
        {
            try
            {
                string[] names = File.ReadAllLines(Path.Join(directorySalvataggio, "partecipanti.txt"))[0].Split(',');
                return names;
            }
            catch
            {
                return null;
            }
        }

        /**
         * <summary>
         * Metodo per controllare i dati dei calciatori
         * </summary>
         * <returns>
         * Array di stringhe con i nomi dei giocatori
         * </returns>
         */
        public string[] ValidaGiocatori()
        {
            try
            {
                string[] ids = File.ReadAllLines(Path.Join(directorySalvataggio, "giocatori.txt"))[0].Split(',');
                string[] nomi = File.ReadAllLines(Path.Join(directorySalvataggio, "giocatori.txt"))[1].Split(',');
                string[] prezzi = File.ReadAllLines(Path.Join(directorySalvataggio, "giocatori.txt"))[2].Split(',');
                string[] difesa = File.ReadAllLines(Path.Join(directorySalvataggio, "giocatori.txt"))[3].Split(',');
                string[] attacco = File.ReadAllLines(Path.Join(directorySalvataggio, "giocatori.txt"))[4].Split(',');
                string[] parate = File.ReadAllLines(Path.Join(directorySalvataggio, "giocatori.txt"))[5].Split(',');

                if (nomi.Length != ids.Length || prezzi.Length != ids.Length || difesa.Length != ids.Length || attacco.Length != ids.Length || parate.Length != ids.Length)
                    return null;
                return ids;
            }
            catch
            {
                return null;
            }
        }
    }

    /**
     * <summary>
     * Classe principale del programma
     * </summary>
     */
    class Fantacalcio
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
                if (!Directory.Exists(salvataggio.SavesDirectory))
                {
                    //Controllo se gli aromenti (dalla riga di comando) sono due
                    //Se questo è vero significa che la finestra (dovrebbe) essere stata aperta dal processo iniziale e quindi non è necessario gestire l'errore
                    if (args.Length == 2) //Non faccio utilizzo delle parentesi {} in quanto è presente solo un istruzione da eseguire.
                        Environment.Exit(-1); //Termino il processo e chiudo la finestra
                    //Scrivo sulla console il messaggio specificato. In questo caso un messaggio di errore
                    Console.WriteLine(" La cartella di configurazione non è stata trovata, creazione della cartella in corso...");
                    //(se non esiste già) creo la cartella dei salvataggi
                    Directory.CreateDirectory(salvataggio.SavesDirectory);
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
                if (args[1] == "/ff") MainFantasticFunction();
            }
            else //Se il processo non ha ricevuto argomenti allora avvia il MainGestore()
            {
                MainGestore();
            }
        }

        //---- FUNZIONE CLEAR CONSOLE
        static void ClearConsole()
        {
            //Imposto il colore di sfondo
            Console.BackgroundColor = ConsoleColor.Gray;
            //Imposto il colore del testo
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Clear();
            Version version = new Version();
            Console.WriteLine(" Fantacalcio Console Versione " + version.name);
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
            int cursore = Console.CursorTop;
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

            if (left + top != 0)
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
                    Console.BackgroundColor = ConsoleColor.Black;
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Clear();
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
            string[] saveNames = new string[] { "Salvataggio vuoto 1", "Salvataggio vuoto 2", "Salvataggio vuoto 3", "Salvataggio vuoto 4" };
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
            foreach (string name in saveNames)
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
                    int[] cursorPosition = new int[] { Console.CursorLeft, Console.CursorTop };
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

            string[] IdGiocatori = salvataggio.ValidaGiocatori();
            if (salvataggio.GetPartecipanti() == null)
            {
                InserisciPartecipanti(numeroSalvataggio);
            }
            if (IdGiocatori == null)
            {
                InserisciGiocatori(numeroSalvataggio, true);
                Console.ReadLine();
            }
            Console.ReadKey();
        }

        static void InserisciGiocatori(int numeroSalvataggio, bool primaVolta)
        {
            Salvataggio salvataggio = new Salvataggio();
            salvataggio.SetId(numeroSalvataggio);
            bool terminato = false;
            string[] ids = new string[0];
            string[] nomi = new string[0];
            string[] prezzi = new string[0];
            string[] difesa = new string[0];
            string[] attacco = new string[0];
            string[] parate = new string[0];
            Random random = new Random();
            do
            {
                string[] dati = new string[] { "il nome", "il costo", "la percentuale di difesa", "la percentuale di attacco", "la percentuale di parata" };
                string[] currentdata = new string[6];
                bool unico = false;
                while (unico == false)
                {
                    unico = false;
                    Console.WriteLine("aa");
                    currentdata[0] = Convert.ToString(random.Next(1000, 9999));
                    if (ids.Length > 0)
                    {
                        foreach (string id in ids)
                        {
                            if (id == currentdata[0])
                            {
                                unico = false;
                            }
                            else
                            {
                                unico = true;
                            }
                        }
                    }
                    else
                    {
                        unico = true;
                    }
                }
                int minGiocatori = ((File.ReadAllLines(Path.Join(salvataggio.GetDirectorySalvataggio(), "partecipanti.txt"))[0].Split(',').Length * 11) + 11);
                for (int i = 0; i < dati.Length; i++)
                {
                    ClearConsole();
                    Console.WriteLine(" -- Strumento di inserimento giocatori - Lascia un campo vuoto per terminare l'operazione. \n");
                    Console.WriteLine(" ({1}/{2}) -- Inserisci {0} del giocatore che desideri inserire:", dati[i], ids.Length, minGiocatori);
                    string dato = InserimentoDati();
                    if (dato == "")
                    {
                        i = dati.Length;
                        currentdata = null;
                    }
                    else
                    {
                        currentdata[i + 1] = dato;
                    }
                }
                if (currentdata != null)
                {
                    Array.Resize(ref ids, ids.Length + 1);
                    ids[ids.Length - 1] = currentdata[0];

                    Array.Resize(ref nomi, nomi.Length + 1);
                    nomi[nomi.Length - 1] = currentdata[1];

                    Array.Resize(ref prezzi, prezzi.Length + 1);
                    prezzi[prezzi.Length - 1] = currentdata[2];

                    Array.Resize(ref difesa, difesa.Length + 1);
                    difesa[difesa.Length - 1] = currentdata[3];

                    Array.Resize(ref attacco, attacco.Length + 1);
                    attacco[attacco.Length - 1] = currentdata[4];

                    Array.Resize(ref parate, parate.Length + 1);
                    parate[parate.Length - 1] = currentdata[5];
                }
                else if(currentdata == null && minGiocatori > ids.Length){
                    Console.WriteLine(" Devono esserci almeno {0} giocatori.", minGiocatori);
                    Console.ReadKey();
                }else if(currentdata == null && minGiocatori <= ids.Length)
                {
                    terminato = true;
                }
            } while (terminato == false);

            string[] fileLines = new string[6];
            string savePath = Path.Join(salvataggio.GetDirectorySalvataggio(), "giocatori.txt");
            if (primaVolta == false)
            {
                for (int i = 0; i <= 5; i++)
                {
                    fileLines[i] = File.ReadAllLines(savePath)[i] + ",";
                }
            }
            fileLines[0] = fileLines[0] + Stringify(ids);
            fileLines[1] = fileLines[1] + Stringify(nomi);
            fileLines[2] = fileLines[2] + Stringify(prezzi);
            fileLines[3] = fileLines[3] + Stringify(difesa);
            fileLines[4] = fileLines[4] + Stringify(attacco);
            fileLines[5] = fileLines[5] + Stringify(parate);
            File.WriteAllLines(savePath, fileLines);
        }

        static void InserisciPartecipanti(int numeroSalvataggio)
        {
            ClearConsole();
            Console.WriteLine(" Quanti crediti avranno i giocatori all'inizio? (Questo valore non potra più essere cambiato)");
            string min_crediti = InserimentoDati();
            Salvataggio salvataggio = new Salvataggio();
            salvataggio.SetId(numeroSalvataggio);
            bool terminato = false;
            string[] nomi = new string[0];
            string[] crediti = new string[0];
            do
            {
                ClearConsole();
                Console.WriteLine(" Per iniziare, aggiungi i partecipanti. \n Ricorda che ogni partecipante rappresenta una squadra e che i partecipanti devono essere di numero pari.");
                string nome = InserimentoDati();
                if (nome == "")
                {
                    terminato = true;
                }
                else
                {
                    Array.Resize(ref nomi, nomi.Length + 1);
                    nomi[nomi.Length - 1] = nome;
                    Array.Resize(ref crediti, crediti.Length + 1);
                    crediti[crediti.Length - 1] = min_crediti;
                }
            } while (terminato == false);
            string[] fileLines = new string[2];
            string savePath = Path.Join(salvataggio.GetDirectorySalvataggio(), "partecipanti.txt");
            fileLines[0] = fileLines[0] + Stringify(nomi);
            fileLines[1] = fileLines[1] + Stringify(crediti);
            File.WriteAllLines(savePath, fileLines);
            Console.ReadKey();
        }

        static string InserimentoDati()
        {
            Console.CursorVisible = true;
            Console.Write("\n   > ");
            string inserimento = Console.ReadLine();
            FantasticFunction FantasticFunction = new FantasticFunction(inserimento);
            Console.CursorVisible = false;
            return inserimento;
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

                if (currentInput == 0)
                {
                    Console.Write("\n  Nome > ");
                    int[] cursorPosition1 = new int[] { Console.CursorLeft, Console.CursorTop };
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
                    int[] cursorPosition2 = new int[] { Console.CursorLeft, Console.CursorTop };
                    CloseConsole(cursorPosition2[0], cursorPosition2[1]);

                    password = Console.ReadLine();

                    if (password.Length >= 8 && password.Length <= 20)
                    {
                        currentInput = 2;
                    }
                    else
                    {
                        errorText = "(!) La password deve essere tra gli 8 e i 16 caratteri";
                    }
                }

            } while (currentInput == 1 || currentInput == 0);

            if (currentInput == 3)
                return currentInput;

            string[] datiSalvataggio = new string[] { nome, Encrypt(password) };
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
                    string[] filesToDelete = new string[] { "datipartite.txt", "giocatori.txt", "partecipanti.txt", "salvataggio.txt" };
                    foreach (string file in filesToDelete)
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
        static string Stringify(string[] array)
        {
            string dati = "";
            for (int i = 0; i < array.Length; i++)
            {
                if (i == 0)
                {
                    dati = array[i];
                }
                else
                {
                    dati = dati + "," + array[i];
                }
            }
            return dati;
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

        static void MainFantasticFunction() { string[] testo = new string[] { " _____  _   _  _____   _____ _      ______ _____ _____ ___________ _____  ______ _____ _       _____ _____ _   ____  ___  _____ _____  ___    _____ _____ _   _   _____ _____ ", "/  __ \\| | | ||  ___| |_   _| |     | ___ \\  _  |_   _|  ___| ___ \\  ___| |  _  \\  ___| |     /  ___|_   _| | | |  \\/  | /  ___|_   _|/ _ \\  /  __ \\  _  | \\ | | |_   _|  ___|", "| /  \\/| |_| || |__     | | | |     | |_/ / | | | | | | |__ | |_/ / |__   | | | | |__ | |     \\ `--.  | | | | | | .  . | \\ `--.  | | / /_\\ \\ | /  \\/ | | |  \\| |   | | | |__  ", "| |    |  _  ||  __|    | | | |     |  __/| | | | | | |  __||    /|  __|  | | | |  __|| |      `--. \\ | | | | | | |\\/| |  `--. \\ | | |  _  | | |   | | | | . ` |   | | |  __| ", "| \\__/\\| | | || |___   _| |_| |____ | |   \\ \\_/ / | | | |___| |\\ \\| |___  | |/ /| |___| |____ /\\__/ /_| |_| |_| | |  | | /\\__/ /_| |_| | | | | \\__/\\ \\_/ / |\\  |   | | | |___ ", "\\____/ \\_| |_/\\____/   \\___/\\_____/ \\_|    \\___/  \\_/ \\____/\\_| \\_\\____/  |___/ \\____/\\_____/ \\____/ \\___/ \\___/\\_|  |_/ \\____/ \\___/\\_| |_/  \\____/\\___/\\_| \\_/   \\_/ \\____/ ", "", "PREMERE UN TASTO QUALSIASI PER TORNARE AL PROGRAMMA...." }; Console.CursorVisible = false; Console.BackgroundColor = ConsoleColor.Yellow; Console.ForegroundColor = ConsoleColor.Black; Console.Clear(); foreach (string s in testo) { Console.WriteLine(s); } Console.ReadKey(); }
    }

    /// @cond
    class FantasticFunction { public FantasticFunction(string text) { string ltext = text.ToLower(); if (ltext.Contains("ronaldo") || ltext.Contains("sium") || ltext.Contains("juventus")) { ProcessStartInfo p_info = new ProcessStartInfo(); p_info.UseShellExecute = true; p_info.CreateNoWindow = false; p_info.WindowStyle = ProcessWindowStyle.Maximized; p_info.Arguments = "/mode /ff"; p_info.FileName = "Fantacalcio.exe"; Process.Start(p_info); } } }
    /// @endcond
}
