namespace SynchronizationDemo.Domain;

public class ProducerCosumerExperiment
{
    private const int BufferSize = 4;
    private const int NProducers = 2;
    private const int NConsumers = 2;


    public void Run()
    {
        Queue<int> buffer = new();

        var spaziDispobili = new SemaphoreSlim(BufferSize, BufferSize);
        var elementiDisponibili = new SemaphoreSlim(0, BufferSize);
        var accessoTavola = new SemaphoreSlim(1,1);

        Thread[] produttori = new Thread[NProducers];
        Thread[] consumatori = new Thread[NConsumers];

        int nextId = 0;

        void ConsumeSomeProduct(int consumerid)
        {

        }

        void ProduceSomeProduct(int producerid)
        {
            while (true)
            {
                int foodItem = Interlocked.Increment(ref nextId);
                spaziDispobili.Wait();
                try
                {
                    try{
                        accessoTavola.Wait();
                        buffer.Enqueue(foodItem);
                        Console.WriteLine($"Item{foodItem}, producerId : {producerid} , buffer count : {buffer.Count}");
                   }
                    finally
                    {
                        accessoTavola.Release();
                    }
                }catch
                {
                    spaziDispobili.Release();
                }

                elementiDisponibili.Release();
                Thread.Sleep(Random.Shared.Next(100,250));
            }
        }

        for(int i=1; i<NConsumers;i++)
        {
            consumatori[i] = new Thread(()=>ConsumeSomeProduct(i));
            consumatori[i].Start();
        }

        for(int i=1; i<NProducers;i++)
        {
            produttori[i] = new Thread(()=>ProduceSomeProduct(i));
            produttori[i].Start();
        }

        foreach(Thread consumatore in consumatori)
        {
            consumatore.Join();
        }

        foreach(Thread produttore in produttori)
        {
            produttore.Join();
        }


    }
}