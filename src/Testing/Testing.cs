using GameEngine;
using GeomLib;
using Leopotam.EcsLite;
using GameEngineEcs;

namespace Testing
{
    class Game
    {
        public static void Main()
        {
            Sharik sharik = new Sharik()
            {
                c_coordinates = new Point(1, 1),
                c_speed = new Vector(1, 1)
            };
            Wall wall1 = new Wall()
            {
                c_line = new Line()
                {
                    begin = new Point(0, 0),
                    end = new Point(0, 2)
                }
            };
            Wall wall2 = new Wall()
            {
                c_line = new Line()
                {
                    begin = new Point(0, 2),
                    end = new Point(2, 2)
                }
            };
            Wall wall3 = new Wall()
            {
                c_line = new Line()
                {
                    begin = new Point(2, 2),
                    end = new Point(2, 0)
                }
            };
            Wall wall4 = new Wall()
            {
                c_line = new Line()
                {
                    begin = new Point(2, 0),
                    end = new Point(0, 0)
                }
            };
            Scene scene = new Scene();
            scene.AddObject(sharik);
            scene.AddObject(wall1);
            scene.AddObject(wall2);
            scene.AddObject(wall3);
            scene.AddObject(wall4);

            EcsWorld world = new();
            SceneEcsManager.PushScene(world, scene);]
            ref TransformComponent comp = ref world.GetAllPools()
        }
    }
}
