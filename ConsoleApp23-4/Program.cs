using System;
using System.Collections.Generic;
public interface IWorkable
{ 
    void Work();
}

public interface IEatable
{
    void Eat();
}
public class Robot : IWorkable
{
    public void Work()
    {
        Console.WriteLine("ロボットが働く");
    }
}
public class Human : IWorkable, IEatable
{
    public void Work()
    {
        Console.WriteLine("人間が働く");
    }

    public void Eat()
    {
        Console.WriteLine("人間が食事する");
    }
}

