using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praktik13_5
{
    internal class Bird : Animal
    {
        public double WingSpan;
        public string NestType;
        public Bird(string species, int age, string habitat, string diet, double wings, string nest)
            : base(species, age, habitat, diet)
        {
            WingSpan = wings;
            NestType = nest;
        }
    }
}
