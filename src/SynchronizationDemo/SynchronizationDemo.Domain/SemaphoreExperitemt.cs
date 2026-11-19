namespace SynchronizationDemo.Domain;
public class SemaphoreExperiment
{
    public void Run()
    {
        var stampante = new SemaphoreSlim(1,1);
        
        Thread[] lavoratori = new Thread[4];

        for(int i = 0; i < lavoratori.Length; i++)
        {
            int idlavoratore= i+1;

            lavoratori[i] = new Thread(() =>
            {
                Console.WriteLine($"ID {idlavoratore} in attesa di accedere alla stampante.");
                stampante.Wait();

                Console.WriteLine($"ID {idlavoratore} ha ottenuto l'accesso alla stampante.");
                Thread.Sleep(2000);

                Console.WriteLine($"ID {idlavoratore} ha terminato l'uso della stampante.");
                stampante.Release();
            });
        }

        foreach(Thread lavoratore in lavoratori)
        {
            lavoratore.Start();
        }

        // foreach(Thread lavoratore in lavoratori)
        // {
        //     lavoratore.Join();
        // }

        Console.WriteLine("tutti i lavoratori hanno terminato l'accesso alla stampante.");
    }
}
