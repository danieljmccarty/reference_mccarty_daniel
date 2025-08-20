using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace reference_mccarty_daniel
{
    internal class Class1 : Interface1
    {
        //my sedan

        public double Speed { get; private set; }

        public int Wheels { get; private set; }

        public string LicensePlate { get; private set; }

        public Class1(double speed)
        {
            Wheels = 4;
            Speed = speed;
            LicensePlate = "p1n@99le";
        }

        public void stringify()
        {
            Console.WriteLine($"The Sedan is traveling at the speed of {Speed} on {Wheels} wheels with a License PLate # of {LicensePlate}. ");
        }

        public void IncreaseSpeed() 
        {
            Speed += 5;
        }

        public void DecreaseSpeed()
        {
            Speed -= 5;
        }
    }
}
