using GameEngine;
using GeomLib;
using Leopotam.EcsLite;
using GameEngineEcs;
using System.Reflection;

namespace Testing
{
    class Testing
    {

        public static void Main()
        {
            Sharik sharik = new Sharik()
            {
                c_coordinates = new Point(2, 1),
                c_speed = new Vector(10, 10),
                c_radius = 0.5
            };
            Wall wall1 = new Wall()
            {
                c_line = new Line()
                {
                    begin = new Point(0, 0),
                    end = new Point(0, 10)
                }
            };
            Wall wall2 = new Wall()
            {
                c_line = new Line()
                {
                    begin = new Point(0, 10),
                    end = new Point(10, 10)
                }
            };
            Wall wall3 = new Wall()
            {
                c_line = new Line()
                {
                    begin = new Point(10, 10),
                    end = new Point(10, 0)
                }
            };
            Wall wall4 = new Wall()
            {
                c_line = new Line()
                {
                    begin = new Point(10, 0),
                    end = new Point(0, 0)
                }
            };
            Scene scene = new Scene();
            scene.AddObject(sharik);
            scene.AddObject(wall1);
            scene.AddObject(wall2);
            scene.AddObject(wall3);
            scene.AddObject(wall4);

            Vector test = new Vector(1, 1);
            Vector mirror = new Vector(-0.5, 1);
            Console.WriteLine( $"{test.Reflect(mirror).x} {test.Reflect(mirror).y}");

            Game game = new Game();
            game.InitFromScene(scene);

            int Frame = 0;
            while (Frame < 100)
            {
                ++Frame;
                game.RunAll();
                Thread.Sleep(250);
            }
        }
    }
}
