using System.Collections.Generic;
using MutationSurvivor.Content;
using MutationSurvivor.Inputs;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MutationSurvivor.Tests
{
    public class ContentTests
    {
        private const string ControlsPath = "Assets/Game/Settings/Input/MutationSurvivorControls.inputactions";

        [Test]
        public void EmptyGameConfigReportsMissingReferences()
        {
            var config = ScriptableObject.CreateInstance<GameConfig>();
            var errors = new List<string>();
            config.Validate(errors);
            Assert.IsTrue(errors.Exists(e => e.Contains("Id is empty")));
            Assert.IsTrue(errors.Exists(e => e.Contains("Controls")));
            Object.DestroyImmediate(config);
        }

        [Test]
        public void AllDefinitionAssetsAreValidAndHaveUniqueIds()
        {
            var ids = new HashSet<string>();
            var errors = new List<string>();
            foreach (var guid in AssetDatabase.FindAssets("t:DefinitionBase"))
            {
                var def = AssetDatabase.LoadAssetAtPath<DefinitionBase>(AssetDatabase.GUIDToAssetPath(guid));
                if (def == null) continue;
                def.Validate(errors);
                if (!string.IsNullOrEmpty(def.Id) && !ids.Add(def.Id)) errors.Add("Duplicate Id: " + def.Id);
            }
            Assert.IsEmpty(errors, string.Join("\n", errors));
        }

        [Test]
        public void ControlsAssetContainsRequiredGameplayActions()
        {
            var asset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(ControlsPath);
            Assert.IsNotNull(asset, "Controls asset missing or not imported: " + ControlsPath);
            var map = asset.FindActionMap(InputActionsPlayerInput.MapName);
            Assert.IsNotNull(map);
            Assert.IsNotNull(map.FindAction(InputActionsPlayerInput.MoveAction));
            Assert.IsNotNull(map.FindAction(InputActionsPlayerInput.AimPositionAction));
            Assert.IsNotNull(map.FindAction(InputActionsPlayerInput.DashAction));
            Assert.IsNotNull(map.FindAction(InputActionsPlayerInput.PauseAction));
        }
    }
}
