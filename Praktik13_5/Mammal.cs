using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praktik13_5
{
    internal class Mammal : Animal
    {
        public string FurType;
        public int PregnancyDays;

        public Mammal(string species, int age, string habitat, string diet, string fur, int pregDays)
            : base(species, age, habitat, diet)
        {
            FurType = fur;
            PregnancyDays = pregDays;
        }
    }
}
