using System;

public sealed class Projector
{
    public bool IsOn { get; private set; }

    public void Start()
    {
        IsOn = true;
        Console.WriteLine("Projector is now ON.");
    }

    public void Stop()
    {
        IsOn = false;
        Console.WriteLine("Projector is now OFF.");
    }
}