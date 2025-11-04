using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praktik13_5
{
    internal class Fish : Animal
    {
        public string ScaleType;
        public int Depth;

        public Fish(string species, int age, string habitat, string diet, string scale, int depth)
            : base(species, age, habitat, diet)
        {
            ScaleType = scale;
            Depth = depth;
        }
    }
}
