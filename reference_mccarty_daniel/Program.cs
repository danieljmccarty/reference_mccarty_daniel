using System;

namespace reference_mccarty_daniel
{
    class Program
    {
        static void Main(string[] args)
        {
            Class1 myFirstSedan = new Class1(0);
            Interface1 myAutomobile = myFirstSedan;

            Class1 myOtherSedan = new Class1(0);

            myFirstSedan.IncreaseSpeed();
            Console.WriteLine(myFirstSedan.Speed);
            Console.WriteLine(myAutomobile.Speed);
            Console.WriteLine(myFirstSedan.Equals(myAutomobile));

            myOtherSedan.IncreaseSpeed();
            Console.WriteLine(myFirstSedan.Speed);
            Console.WriteLine(myOtherSedan.Speed);
            Console.WriteLine(myFirstSedan.Equals(myOtherSedan));

            Class2 myTruck = new Class2(50, 500, "MyTrUck");

            myFirstSedan.stringify();
            myAutomobile.stringify();
            myOtherSedan.stringify();
            myTruck.stringify();
        }
    }
}