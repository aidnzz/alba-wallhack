using UnityEngine;

namespace Alba
{
    public class Loader
    {
        private static readonly GameObject game = new GameObject();

        public static void Load()
        {
            game.AddComponent<Cheat>();
            Object.DontDestroyOnLoad(game);
        }

        public static void Unload()
        {
            Object.Destroy(game);
        }
    }
}
