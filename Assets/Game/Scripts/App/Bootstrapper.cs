using System.Collections.Generic;
using MutationSurvivor.Content;
using MutationSurvivor.Platform;
using MutationSurvivor.UI;
using UnityEngine;

namespace MutationSurvivor.App
{
    /// <summary>
    /// Lives only in the Bootstrap scene (build index 0). Validates required dependencies, creates the
    /// <see cref="AppContext"/>, then loads the Menu scene. Contains no gameplay.
    /// </summary>
    public sealed class Bootstrapper : MonoBehaviour
    {
        [SerializeField] private GameConfig config;

        private AppContext _context;
        private string _fatalError;

        private void Awake()
        {
            if (AppContext.Current != null)
            {
                Destroy(gameObject); // duplicate bootstrapper (e.g. Bootstrap scene reloaded)
                return;
            }

            var errors = new List<string>();
            if (config == null)
            {
                errors.Add("Bootstrapper: GameConfig reference is missing.");
            }
            else
            {
                config.Validate(errors);
            }

            if (errors.Count > 0)
            {
                _fatalError = string.Join("\n", errors);
                Debug.LogError("Bootstrap failed:\n" + _fatalError);
                return;
            }

            DontDestroyOnLoad(gameObject);
            PlatformSettings.Apply();
            _context = new AppContext(config);
            AppContext.SetCurrent(_context);
        }

        private void Start()
        {
            if (_context == null) return;
            _context.Scenes.Load(SceneNames.Menu);
        }

        private void OnDestroy()
        {
            if (_context == null) return;
            AppContext.ClearCurrent(_context);
            _context.Dispose();
            _context = null;
        }

        private void OnGUI()
        {
            if (string.IsNullOrEmpty(_fatalError)) return;
            GuiScale.Begin();
            GUI.Label(new Rect(20, 20, GuiScale.Width - 40, GuiScale.Height - 40), "Mutation Survivor failed to start:\n" + _fatalError);
        }
    }
}
