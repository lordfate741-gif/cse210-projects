using System;
using System.Threading;

public class BreathingActivity : Activity
{
    private const int BreatheInSeconds = 4;
    private const int BreatheOutSeconds = 6;

    public BreathingActivity() : base(
        "Breathing Activity",
        "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.")
    {
    }

    protected override void Run()
    {
        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());
        bool breatheIn = true;

        while (SecondsRemaining(endTime) > 0)
        {
            int seconds = breatheIn ? BreatheInSeconds : BreatheOutSeconds;
            seconds = Math.Min(seconds, SecondsRemaining(endTime));

            if (breatheIn)
            {
                Console.Write("Breathe in...  ");
                GrowBar(seconds);
            }
            else
            {
                Console.Write("Breathe out... ");
                ShrinkBar(seconds);
            }

            Console.WriteLine();
            breatheIn = !breatheIn;
        }
    }

    // the bar grows as you breathe in...
    private void GrowBar(int seconds)
    {
        int steps = seconds * 4;
        for (int i = 0; i < steps; i++)
        {
            Console.Write("=");
            Thread.Sleep(250);
        }
    }

    // ...and shrinks as you breathe out.
    private void ShrinkBar(int seconds)
    {
        int steps = seconds * 4;
        Console.Write(new string('=', steps));
        for (int i = 0; i < steps; i++)
        {
            Thread.Sleep(250);
            Console.Write("\b \b");
        }
    }
}