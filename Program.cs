using System;
using System.Threading;

class Program
{
    // Максимум 3 потока одновременно
    static Semaphore semaphore = new Semaphore(3, 3);

    static void Work(object id)
    {
        Console.WriteLine($"Thread {id} чекає...");

        // Возвращаем false, если не удалось получить семафор за 10 секунд
        bool isAcquired = semaphore.WaitOne(10000);

        try
        {
            if (isAcquired)
            {
                Console.WriteLine($"Thread {id} зайшов");
                Thread.Sleep(2000);
            }
            else
            {
                // Не зашли сообщаем об этом
                Console.WriteLine($"Thread {id} не дождался очереди и уходит");
            }
        }
        finally
        {
            // Нельзя вызывать Release если WaitOne вернул false или не вызывался
            if (isAcquired)
            {
                Console.WriteLine($"Thread {id} виходить");
                semaphore.Release();
            }
        }
    }
    static void Main()
    {
        for (int i = 1; i <= 6; i++)
        {
            new Thread(Work).Start(i);
        }
    }
}