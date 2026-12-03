namespace SynchronizationDemo.Domain;

public class ProducerCosumerExperiment
{
    private const int BufferSize = 4;
    private const int NProducers = 2;
    private const int NConsumers = 2;
    private const int NumeroRicheste = 20;
    private const int stopExecution = -1;
    public void Run()
    {
        Queue<int> buffer = new();

        var spaziDispobili = new SemaphoreSlim(BufferSize, BufferSize);
        var elementiDisponibili = new SemaphoreSlim(0, BufferSize);
        var accessoTavola = new SemaphoreSlim(1,1);

        Thread[] produttori = new Thread[NProducers];
        Thread[] consumatori = new Thread[NConsumers];

        int nextId = 0;
        int articoliConsumati= 0;
        int aricoliProdotti=0;

        for(int i=0; i<NConsumers;i++)
        {
            int id = i+1;
            consumatori[i] = new Thread(()=>ConsumeSomeProduct(
                id,
                buffer,
                spaziDispobili,
                elementiDisponibili,
                accessoTavola,
                ref articoliConsumati
            ));
            consumatori[i].Start();
        }

        for(int i=0; i<NProducers;i++)
        {
            int id = i+1;
            produttori[i] = new Thread(()=>ProduceSomeProduct(
                id,
                buffer,
                spaziDispobili,
                elementiDisponibili,
                accessoTavola,
                ref nextId,
                ref aricoliProdotti
            ));
            produttori[i].Start();
        }
        
        foreach(Thread produttore in produttori)
        {
            produttore.Join();
        }

        for(int i = 0 ; i<NConsumers; i++)
        {
            spaziDispobili.Wait();
            accessoTavola.Wait();

            try
            {
                buffer.Enqueue(stopExecution);
                Console.WriteLine("MainThread:");
            }
            finally
            {
                accessoTavola.Release();
            }
            elementiDisponibili.Release();   
        }

        foreach(Thread consumatore in consumatori)
        {
            consumatore.Join();
        }

        Console.WriteLine("finale result: \n");
        Console.WriteLine($"richieste prodotti {aricoliProdotti}");
        Console.WriteLine($"richieste completate {articoliConsumati}");
    }

    private static void ConsumeSomeProduct(int consumerid, Queue<int> buffer, SemaphoreSlim spaziDispobili, SemaphoreSlim elementiDisponibili, SemaphoreSlim accessoTavola, ref int articoliConsumati)
    {
        while (true)
        {
            elementiDisponibili.Wait();

            int item;
    
    
            accessoTavola.Wait();
            try
            {
                 item = buffer.Dequeue();
                Console.WriteLine($"Consumato elemento: {item}, consumerid : {consumerid}");
            }finally
            {
                accessoTavola.Release();
            }

            spaziDispobili.Release();

            if(item == stopExecution)
            {
                Console.WriteLine($" consumerid : {consumerid} terminato");
                return;
            }

            Thread.Sleep(Random.Shared.Next(100,250));
            Interlocked.Increment(ref articoliConsumati);
            Console.WriteLine($" consumerid : {consumerid} terminato");
        }
    }

    private static void ProduceSomeProduct(int producerid ,Queue<int> buffer, SemaphoreSlim spaziDispobili, SemaphoreSlim elementiDisponibili, SemaphoreSlim accessoTavola, ref int nextId, ref int aricoliProdotti)
    {
        while (true)
        {
            int foodItem = Interlocked.Increment(ref nextId);

            if(foodItem > NumeroRicheste)
            {
                break;
            }

            spaziDispobili.Wait();
            try
            {
                try{
                    accessoTavola.Wait();
                    buffer.Enqueue(foodItem);
                    Interlocked.Increment(ref nextId);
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
}
