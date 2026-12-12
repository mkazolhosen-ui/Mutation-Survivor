using UnityEngine;
using UnityEngine.SceneManagement;

namespace MutationSurvivor.App
{
    /// <summary>Thin wrapper over SceneManager so scene flow has one place and missing scenes fail loudly.</summary>
    public sealed class SceneLoader
    {
        public bool Load(string sceneName)
        {
            if (!Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Debug.LogError($"Scene '{sceneName}' cannot be loaded. Is it in Build Settings? Run 'Mutation Survivor > Setup > Run Foundation Setup'.");
                return false;
            }

            SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
            return true;
        }
    }
}
