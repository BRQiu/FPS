using UnityEngine;

namespace SixTargets
{
    /// <summary>
    /// The game is assembled entirely from code so the project has no scene
    /// dependencies. It runs after any scene loads, including the template scene.
    /// </summary>
    public static class GameBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Object.FindObjectOfType<SixTargetsGame>() != null)
            {
                return;
            }

            var gameObject = new GameObject("SixTargetsGame");
            gameObject.AddComponent<SixTargetsGame>();
        }
    }
}
