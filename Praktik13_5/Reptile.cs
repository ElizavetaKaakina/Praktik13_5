using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praktik13_5
{
    internal class Reptile : Animal
    {
        public string SkinType;
        public double Temperature;

        public Reptile(string species, int age, string habitat, string diet, string skin, double temp)
            : base(species, age, habitat, diet)
        {
            SkinType = skin;
            Temperature = temp;
        }
    }
}
