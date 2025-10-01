using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3ISIP223_Zadania
{
    internal class Program
    {
        static void Main(string[] args)
        {
        }
    }

    class Transport
    {
        public string Stamp { get; set; }
        public double Price {get; set;}
        public string EnergySource {get; set;}
        public string Purpose {get; set;}

        public int EnginePower {get; set;}
        public int NumbWheels {get; set;}
        public int MaxSpeed {get; set;}

        public Transport(string stamp, double price, string energy, int enginePow, int numWheels, int maxSpeed, string purpose) { 
            Stamp = stamp;
            Price = price;
            EnergySource = energy;
            EnginePower = enginePow;
            NumbWheels = numWheels;
            MaxSpeed = maxSpeed;
            Purpose = purpose;
        }

        public virtual void GetEnginePower()
        {
            Console.WriteLine($"Мощность двигателя: {EnginePower}.");
        }
        public virtual void GetNumbWheelsr()
        {
            Console.WriteLine($"Количество колес: {NumbWheels}.");
        }
        public virtual void GetMaxSpeed()
        {
            Console.WriteLine($"Максимальная скорость: {MaxSpeed}.");
        }
    }

    class Car : Transport
    {
        public Car(string stamp, double price, string energy, int enginePow, int numWheels, int maxSpeed, string purpose) :base(stamp, price, energy, enginePow, numWheels, maxSpeed, purpose){}
    }
    class Scooter : Transport
    {
        public Scooter(string stamp, double price, string energy, int enginePow, int numWheels, int maxSpeed, string purpose) :base(stamp, price, energy, enginePow, numWheels, maxSpeed, purpose){}
    }
    class ElectricScooter : Transport
    {
        public ElectricScooter(string stamp, double price, string energy, int enginePow, int numWheels, int maxSpeed, string purpose) :base(stamp, price, energy, enginePow, numWheels, maxSpeed, purpose){}
    }
}
