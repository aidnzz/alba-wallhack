using UnityEngine;

namespace Alba
{
    internal static class Game
    {
        internal static CharacterMovement Movement() 
        {
            return Singleton<DiscoverableManager>.Instance.GetDiscoverable<CharacterMovement>();
        }

        internal static CameraTargetProfile Profile() 
        {
            return Singleton<DiscoverableManager>.Instance.GetDiscoverable<CameraTargetProfile>();
        }

        internal static AIActor[] Entities()
        {
            return Object.FindObjectsOfType<AIActor>();
        }
    }
}
