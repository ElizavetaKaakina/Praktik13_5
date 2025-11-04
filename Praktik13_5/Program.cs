using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praktik13_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Mammal lion = new Mammal("Лев", 5, "Савана", "Мясо", "Короткая грива", 110);
            lion.Feed();

            Bird eagle = new Bird("Орел", 3, "Горы", "Падаль", 2.1, "Гнездо на скалах");
            eagle.Feed();

            Reptile snake = new Reptile("Удав", 4, "Тропики", "Мышь", "Чешуя", 28.5);
            snake.Feed();

            Fish shark = new Fish("Акула", 7, "Океан", "Рыба", "Крупная чешуя", 1000);
            shark.Feed();
        }
    }
}
