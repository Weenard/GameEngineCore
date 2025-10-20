using System;
using GameEngine;
using System.Runtime.CompilerServices;

namespace Testing
{
    class proga
    {
        public static void Main()
        {
            Sharik sharik = new Sharik()
            {
                Coordinates = new Point(0, 0),
                Speed = new Point(1, 1)
            };
            Console.WriteLine(sharik.Speed.x);
        }
    }
}
