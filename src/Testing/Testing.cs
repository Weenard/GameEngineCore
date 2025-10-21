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
            Sharik sharik_slow = new Sharik()
            {
                c_coordinates = new Point(2, 1),
                c_speed = new Vector(0.15, 0.1),
                c_radius = 0.6
            };
            Wall wall1 = new Wall()
            {
                c_line = new Line()
                {
                    begin = new Point(0, -10),
                    end = new Point(0, 20)
                }
            };
            Wall wall2 = new Wall()
            {
                c_line = new Line()
                {
                    begin = new Point(-10, 10),
                    end = new Point(20, 10)
                }
            };
            Wall wall3 = new Wall()
            {
                c_line = new Line()
                {
                    begin = new Point(10, 20),
                    end = new Point(10, -10)
                }
            };
            Wall wall4 = new Wall()
            {
                c_line = new Line()
                {
                    begin = new Point(20, 0),
                    end = new Point(-10, 0)
                }
            };
            Scene scene = new Scene();
            scene.AddObject(sharik);
            scene.AddObject(wall1);
            scene.AddObject(wall2);
            scene.AddObject(wall3);
            scene.AddObject(wall4);

            Scene scene1 = new Scene();
            scene1.AddObject(sharik_slow);
            scene1.AddObject(wall1);
            scene1.AddObject(wall2);
            scene1.AddObject(wall3);
            scene1.AddObject(wall4);

            Game game = new Game();
            game.InitFromScene(scene);

            Game game_slow = new Game();
            game_slow.InitFromScene(scene1);
            
            int Frame = 0;
            Console.WriteLine("Test 1: large speed");
            while (Frame < 8)
            {
                Console.WriteLine($"--------------- Frame number {Frame} ---------------");
                game.RunAll();
                Thread.Sleep(250);
                ++Frame;
            }
            Frame = 0;
            Console.WriteLine("Test 2: slow speed");
            while (Frame < 200)
            {
                Console.WriteLine($"--------------- Frame number {Frame} ---------------");
                game_slow.RunAll();
                Thread.Sleep(10);
                ++Frame;
            }
        }
    }
}
