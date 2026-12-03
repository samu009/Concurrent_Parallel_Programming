namespace AsyncParallelDemo.Domain;

public static class CarMachineExperiment
{
    private const int Frames = 36;
    private const int FrameDelayMilliseconds = 120;
    private const int PrimeSearchLimit = 6_000_000;
    private const string Car = "  o_o\\";

    public static readonly object ConsoleLock = new();

    public static void RunSynchronously()
    {
         PrepareScreen("VERSIONE SINCRONA", "Prima si muove l'auto, poi il thread conta i numeri primi.");
        var totalTimer = System.Diagnostics.Stopwatch.StartNew();

        for (int frame = 0; frame < Frames; frame++)
        {
            RenderCar(frame);
            Thread.Sleep(FrameDelayMilliseconds); // Il thread corrente resta occupato per tutta la pausa.
        }

        RenderStatus($"Calcolo CPU: primi fino a {PrimeSearchLimit:N0} (in corso, thread bloccato)...");
        int primeCount = CountPrimes(PrimeSearchLimit);
        totalTimer.Stop();

        Console.SetCursorPosition(0, 6);
        Console.WriteLine($"Primi trovati: {primeCount:N0} | tempo totale: {totalTimer.ElapsedMilliseconds} ms.");
        Console.SetCursorPosition(0, 7);
        Console.WriteLine("Fine versione sincrona.");
    }


    public static async Task RunAsynchronouslyAsync()
    {
        PrepareScreen("VERSIONE ASINCRONA", "L'auto si muove mentre il ThreadPool conta i numeri primi.");
        var totalTimer = System.Diagnostics.Stopwatch.StartNew();

        Task carTask = AnimateCarAsync();
        RenderStatus($"Calcolo CPU: primi fino a {PrimeSearchLimit:N0} (in corso, eseguito da un altro thread)...");

        //task.run evita di eseguire azione sul thread principale, ma la esegue su un thread del threadpool, così l'animazione può continuare senza bloccare il thread principale.
        Task<int> primeTask = Task.Run(() => CountPrimes(PrimeSearchLimit));

        await Task.WhenAll(carTask, primeTask); // Attende che entrambe le attività siano completate.
        int primeCount = await primeTask;

        totalTimer.Stop();

        Console.SetCursorPosition(0, 6);
        Console.WriteLine($"Primi trovati: {primeCount:N0} | tempo totale: {totalTimer.ElapsedMilliseconds} ms.");
        Console.SetCursorPosition(0, 7);
        Console.WriteLine("Fine versione asincrona: animazione e calcolo completati.");
    }


// non si usa trhead.sleep perché blocca il threaqd principale ma usiamo task.delay che non blocca il thread principale ma restituisce il controllo al threadpool per eseguire altre operazioni.
    private static async Task AnimateCarAsync()
    {
        for (int frame = 0; frame < Frames; frame++)
        {
            RenderCar(frame);
            await Task.Delay(FrameDelayMilliseconds);
        }
    }

    private static void PrepareScreen(string title, string explanation)
    {
        Console.Clear();
        Console.WriteLine(title);
        Console.WriteLine(explanation);
        Console.WriteLine("Il conteggio CPU è identico nelle due prove; cambia quando viene eseguito.");
        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();
    }

    private static int CountPrimes(int limit)
    {
        int count = 0;
        for (int candidate = 2; candidate <= limit; candidate++)
        {
            bool isPrime = true;
            for (int divisor = 2; divisor <= candidate/divisor; divisor++)
            {
                if (candidate % divisor == 0)
                {
                    isPrime = false;
                    break; // Un divisore basta a escludere il candidato.
                }
            }
            if (isPrime) 
				count++;
        }
        return count;
    }

    private static void RenderCar(int frame)
    {
          lock (ConsoleLock)
        {
            const int row = 4;
            int maxOffset = Math.Max(0, Math.Min(50, Console.WindowWidth - Car.Length - 1));
            int offset = (int)((long)frame * maxOffset / (Frames - 1));
            Console.SetCursorPosition(0, row);
            Console.Write(new string(' ', maxOffset + Car.Length + 2)); // Cancella la posizione precedente dell'auto.
            Console.SetCursorPosition(offset, row);
            Console.Write(Car);
        }
    }

    private static void RenderStatus(string message)
    {
        lock (ConsoleLock)
        {
            Console.SetCursorPosition(0, 5);
            Console.Write(message.PadRight(Math.Max(1, Console.WindowWidth - 1)));
        }
    }
}

