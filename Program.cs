using System;
using System.Collections.Generic;

abstract class Vehicle
{
    public string Brand, Model;
    public int Year;
    public abstract void Start();
    public abstract void Stop();
}

class Car : Vehicle
{
    public int Doors;
    public string Transmission;
    public override void Start() => Console.WriteLine($"{Brand} {Model} завёлся");
    public override void Stop() => Console.WriteLine($"{Brand} {Model} заглушен");
}

class Motorcycle : Vehicle
{
    public string BodyType;
    public bool HasBox;
    public override void Start() => Console.WriteLine($"{Brand} {Model} завёлся");
    public override void Stop() => Console.WriteLine($"{Brand} {Model} заглушен");
}

class Garage
{
    public List<Vehicle> Vehicles = new List<Vehicle>();
    public void Add(Vehicle v) => Vehicles.Add(v);
    public void Remove(Vehicle v) => Vehicles.Remove(v);
}

class Fleet
{
    public List<Garage> Garages = new List<Garage>();
    public void Add(Garage g) => Garages.Add(g);
    public void Remove(Garage g) => Garages.Remove(g);
}

class Program
{
    static void Main()
    {
        Car c = new Car { Brand="Toyota", Model="Camry", Year=2020, Doors=4, Transmission="AT" };
        Motorcycle m = new Motorcycle { Brand="Yamaha", Model="R1", Year=2019, BodyType="Sport", HasBox=false };

        Garage g1 = new Garage();
        g1.Add(c);
        g1.Add(m);

        Fleet f = new Fleet();
        f.Add(g1);

        c.Start();
        m.Start();
        c.Stop();
    }
}
