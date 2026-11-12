using System.Runtime.InteropServices.Marshalling;

namespace ThreadDemo.Domain;

public class ThreadExperiments
{
    private static int count = 0;
    private static object gate = new();

    public void RunSequential()
    {
        Work("A");
        Work("B");
    }

    public void RunThreads()
    {
        Thread thread1 = new(()=> Work("A"));
        Thread thread2 = new(()=> Work("B"));
        Console.WriteLine("Starting threads........");

        thread1.Start();
        Thread.Sleep(50);
        
        thread2.Start();
        Thread.Sleep(250);

        Console.WriteLine("This line is written by main thread");

        thread1.Join();
        thread2.Join();

        Console.WriteLine("All finished");
    }

    public void RunThreadBackground()
    {
        Thread thread1 = new(() => Work("A"));
        Thread thread2 = new(() => Work("B"));

        thread1.IsBackground = false;
        thread2.IsBackground = true;

        Console.WriteLine("Starting threads........");

        thread1.Start();
        thread2.Start();

        thread1.Join();
        thread2.Join();

        Console.WriteLine("This line is written by main thread");
    }

        public void ShowThreadProperties()
    {
        Thread thread = Thread.CurrentThread;
        Console.WriteLine($"Thread ID:{thread.ManagedThreadId}");
        Console.WriteLine($"Thread name: {thread.Name}");
        Console.WriteLine($"Thread Priority: {thread.Priority}");
        Console.WriteLine($"Thread Background: {thread.IsBackground}");
    }

    public (int Expected, int Actual) RunCounter(bool userlock, int iterations=20_000)
    {

        Thread t1 = new Thread(() => Increment(userlock, iterations));
        Thread t2 = new Thread(() => Increment(userlock, iterations));

        t1.Start();
        t2.Start();

        t1.Join();
        t2.Join();

        return (iterations*2 , count);
    }

    
    private static void Increment(bool userlock, int iterations)
    {
        for (int i=0; i<= iterations; i++)
        {
            if (userlock)
            {
                lock (gate)
                {
                    count +=1;
                }
            }
            else
            {
                count +=1;
            }
               
        }
    }

    private void Work(string name)
    {
        for (int i=0 ; i<=5; i ++){
            Console.WriteLine($"{name}; Thread: {Thread.CurrentThread.ManagedThreadId}; index {i}");
            Thread.Sleep(100);
        }
    }
}
