using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praktik13_5
{
    internal class Animal
    {
        public string Species;
        public int Age;
        public string Habitat;
        public string Diet;

        public Animal(string species, int age, string habitat, string diet)
        {
            Species = species;
            Age = age;
            Habitat = habitat;
            Diet = diet;
        }

        public void Feed()
        {
            Console.WriteLine(Species + " питается: " + Diet);
        }
    }
}
