using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace reference_mccarty_daniel
{
    class Class2 : Interface1
    {
        //my truck

        public double Speed { get; private set; }

        public int Wheels { get; private set; }

        public string LicensePlate { get; private set; }

        public double weight { get; }

        public Class2(double speedParam, double weightParam, string LicenseNum) 
        {
            Speed = speedParam;
            weight = weightParam;
            LicensePlate = LicenseNum;

            if (weight < 400)
            {
                Wheels = 8;
            }
            else
            {
                Wheels = 12;
            }
        }

        public void stringify()
        {
             Console.WriteLine($"The Truck is traveling at a speed of {Speed} on {Wheels} wheels, with a licence place # of {LicensePlate}!");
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
