using OpenTK;
using OpenTK.Mathematics;

namespace BrewLib.Graphics.Cameras
{
    public static class CameraExtensions
    {
        // Vector

        public static Vector3 ToScreen(this Camera camera, Vector2 worldCoords)
            => camera.ToScreen(new Vector3(worldCoords));

        public static Vector2 ToCamera(this Camera from, Camera to, Vector2 coords)
            => to.FromScreen(from.ToScreen(coords).Xy).Xy;

        public static Vector2 ToCamera(this Camera from, Camera to, Vector3 coords)
            => to.FromScreen(from.ToScreen(coords).Xy).Xy;

        // Box2

        public static Box2 ToScreen(this Camera camera, Box2 worldBox2)
            => new Box2(camera.ToScreen(worldBox2.Min).Xy, camera.ToScreen(worldBox2.Max).Xy);

        public static Box2 FromScreen(this Camera camera, Box2 screenBox2)
            => new Box2(camera.FromScreen(screenBox2.Min).Xy, camera.FromScreen(screenBox2.Max).Xy);

        public static Box2 ToCamera(this Camera from, Camera to, Box2 box2)
            => new Box2(from.ToCamera(to, box2.Min), from.ToCamera(to, box2.Max));
    }
}
