using GameEngine;
using GeomLib;
using GameEngineEcs;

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

            Sharik sharik_different = new Sharik()
            {
                c_coordinates = new Point(5, 5),
                c_speed = new Vector(4, 5),
                c_radius = 1
            }; 

            Sharik sharik_slow = new Sharik()
            {
                c_coordinates = new Point(2, 1),
                c_speed = new Vector(0.15, 0.1),
                c_radius = 0.6
            };

            // walls for square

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

            // walls for rombik

            Wall wall5 = new Wall()
            {
                c_line = new Line()
                {
                    begin = new Point(0, 15),
                    end = new Point(15, 0)
                }
            };
            Wall wall6 = new Wall()
            {
                c_line = new Line()
                {
                    begin = new Point(-5, 10),
                    end = new Point(10, -5)
                }
            };
            Wall wall7 = new Wall()
            {
                c_line = new Line()
                {
                    begin = new Point(-5, 0),
                    end = new Point(10, -15)
                }
            };
            Wall wall8 = new Wall()
            {
                c_line = new Line()
                {
                    begin = new Point(0, -5),
                    end = new Point(15, 10)
                }
            };

            Scene scene = new Scene();
            scene.AddObject(sharik)
                .AddObject(wall1)
                .AddObject(wall2)
                .AddObject(wall3)
                .AddObject(wall4);

            Scene scene1 = new Scene();
            scene1.AddObject(sharik_slow)
                .AddObject(wall1)
                .AddObject(wall2)
                .AddObject(wall3)
                .AddObject(wall4);

            Scene scene2 = new Scene();
            scene2.AddObject(sharik_different)
                .AddObject(wall5)
                .AddObject(wall6)
                .AddObject(wall7)
                .AddObject(wall8);

            Game game = new Game();
            game.InitFromScene(scene);

            Game game_slow = new Game();
            game_slow.InitFromScene(scene1);

            Game game_rombik = new Game();
            game_rombik.InitFromScene(scene2);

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
            while (Frame < 50)
            {
                Console.WriteLine($"--------------- Frame number {Frame} ---------------");
                game_slow.RunAll();
                Thread.Sleep(10);
                ++Frame;
            }
            Frame = 0;
            Console.WriteLine("Test 3: rombik");
            while (Frame < 10)
            {
                Console.WriteLine($"--------------- Frame number {Frame} ---------------");
                game_rombik.RunAll();
                Thread.Sleep(200);
                ++Frame;
            }
        }
    }
}
