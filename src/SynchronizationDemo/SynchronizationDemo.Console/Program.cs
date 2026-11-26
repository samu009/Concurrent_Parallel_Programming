using SynchronizationDemo.Domain;

var semaforo = new SemaphoreExperiment();
var producerCosumer = new ProducerCosumerExperiment();

bool termina = false;

while (!termina)
{
    Console.WriteLine();
    Console.WriteLine("=== SYNCHRONIZATION DEMO ===");
    Console.WriteLine("1. Semaforo");
    Console.WriteLine("2. produttore consumatore");
    Console.WriteLine("0. Esci");
    Console.Write("Scelta: ");

    switch (Console.ReadLine())
    {
        case "1":
            semaforo.Run();
            break;

        case "2":
            producerCosumer.Run();
            break;

        case "3":
            break;

        case "0":
            termina = true;
            break;

        default:
            Console.WriteLine("Scelta non valida.");
            break;
    }
}

Console.WriteLine("SynchronizationDemo terminato.");