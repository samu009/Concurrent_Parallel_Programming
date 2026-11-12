namespace SynchronizationDemo.Domain;

public class SemaphoreExperiment
{
    public void Run()
    {
        var stampante = new SemaphoreSlim(1,1);
        
        Thread[] lavoratori = new Thread[4];
        int idlavoratore = 0;

        for(int i = 0; i < lavoratori.Length; i++)
        {
            idlavoratore= i+1;
            lavoratori[i] = new Thread(() =>
            {
                Console.WriteLine($"ID: {idlavoratore} vuole accedere alla risorsa condivisa");
                stampante.Wait();
                Console.WriteLine($"ID: {idlavoratore} ottiene l'accesso alla risorsa condivisa");
                Thread.Sleep(1500);
                Console.WriteLine($"ID: {idlavoratore} rilascia la risorsa condivisa");
                stampante.Release();
            });
        }

        foreach(Thread lavoratore in lavoratori)
        {
            lavoratore.Start();
        }

        foreach(Thread lavoratore in lavoratori)
        {
            lavoratore.Join();
        }

        Console.WriteLine("tutti i lavoratori hanno terminato l'accesso alla stampante.");
    }
}
