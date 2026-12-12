using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MutationSurvivor.Tests
{
    /// <summary>
    /// Checks what Foundation Setup configures for rendering (P20): URP Universal (3D) renderer assets for PC, Android
    /// and Web, assigned to every Quality level (levels 0-2 Android, 3 Web, 4 and above PC), and the default pipeline.
    /// Requires Foundation Setup to have been run.
    /// </summary>
    public class RenderPipelineSetupTests
    {
        private static string ExpectedConfig(int level) => level <= 2 ? "Android" : level == 3 ? "Web" : "PC";

        [Test]
        public void DefaultPipelineIsTheUniversal3DPcAsset()
        {
            var asset = GraphicsSettings.defaultRenderPipeline;
            Assert.IsNotNull(asset, "No default render pipeline. Run Foundation Setup.");
            Assert.AreEqual("UniversalRP3D_PC", asset.name);
            Assert.IsInstanceOf<UniversalRenderPipelineAsset>(asset);
        }

        [Test]
        public void EveryQualityLevelUsesTheExpectedUniversal3DConfiguration()
        {
            string[] names = QualitySettings.names;
            for (int i = 0; i < names.Length; i++)
            {
                var asset = QualitySettings.GetRenderPipelineAssetAt(i);
                Assert.IsNotNull(asset, $"Quality level {i} ('{names[i]}') has no render pipeline asset.");
                Assert.AreEqual("UniversalRP3D_" + ExpectedConfig(i), asset.name, $"Quality level {i} ('{names[i]}')");
            }
        }

        [Test]
        public void EveryConfigurationUsesAUniversalRendererNotTheTwoDRenderer()
        {
            foreach (string config in new[] { "PC", "Android", "Web" })
            {
                var asset = UnityEditor.AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>($"Assets/Game/Settings/URP/UniversalRP3D_{config}.asset");
                Assert.IsNotNull(asset, $"UniversalRP3D_{config}.asset missing. Run Foundation Setup.");
                Assert.IsInstanceOf<UniversalRenderer>(asset.scriptableRenderer, config);
            }
        }
    }
}
