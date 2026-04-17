using System;

class Counter
{
    public delegate void ThresholdReachedHandler(int count);

    public event ThresholdReachedHandler OnThresholdReached;

    private int count = 0;
    private int threshold;

    public Counter(int threshold)
    {
        this.threshold = threshold;
    }

    public void Increment()
    {
        count++;
        Console.WriteLine($"Counter: {count}");

        if (count == threshold)
        {
            OnThresholdReached?.Invoke(count);
        }
    }
}

class Program
{
    static void Main()
    {
        Counter counter = new Counter(5);

        counter.OnThresholdReached += NotifyUser;
        counter.OnThresholdReached += LogMessage;

        for (int i = 0; i < 7; i++)
        {
            counter.Increment();
        }
    }

    static void NotifyUser(int count)
    {
        Console.WriteLine($"🚨 Threshold reached at {count}!");
    }

    static void LogMessage(int count)
    {
        Console.WriteLine($"[LOG] Counter hit {count}");
    }
}