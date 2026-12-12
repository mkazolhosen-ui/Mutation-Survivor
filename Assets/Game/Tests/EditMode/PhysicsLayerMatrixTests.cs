using NUnit.Framework;
using UnityEngine;

namespace MutationSurvivor.Tests
{
    /// <summary>
    /// Checks the Physics (3D) collision matrix (ARCHITECTURE.md; P22, P26, P38). Requires Foundation Setup to have been run.
    /// 3D physics only: the Physics2D matrix is irrelevant to the 2.5D target and is not checked.
    /// </summary>
    public class PhysicsLayerMatrixTests
    {
        private static int Layer(string name)
        {
            int layer = LayerMask.NameToLayer(name);
            Assert.GreaterOrEqual(layer, 0, $"Layer '{name}' missing. Run Mutation Survivor > Setup > Run Foundation Setup.");
            return layer;
        }

        private static void AssertCollides(string a, string b, bool expected)
        {
            bool collides = !Physics.GetIgnoreLayerCollision(Layer(a), Layer(b));
            Assert.AreEqual(expected, collides, $"{a} x {b}");
        }

        [Test] public void PlayerCollidesWithWorld() => AssertCollides("Player", "World", true);
        [Test] public void PlayerCollidesWithEnemy() => AssertCollides("Player", "Enemy", true);
        [Test] public void EnemyCollidesWithWorld() => AssertCollides("Enemy", "World", true);
        [Test] public void PlayerProjectileHitsEnemyAndWorld() { AssertCollides("PlayerProjectile", "Enemy", true); AssertCollides("PlayerProjectile", "World", true); }
        [Test] public void PlayerProjectileIgnoresPlayer() => AssertCollides("PlayerProjectile", "Player", false);
        [Test] public void EnemyProjectileHitsPlayerAndWorld() { AssertCollides("EnemyProjectile", "Player", true); AssertCollides("EnemyProjectile", "World", true); }
        [Test] public void EnemyProjectileIgnoresEnemy() => AssertCollides("EnemyProjectile", "Enemy", false);
        [Test] public void PlayerPicksUpPickupsButEnemiesDoNot() { AssertCollides("Player", "Pickup", true); AssertCollides("Enemy", "Pickup", false); }

        // New in the 3D matrix (P26, P38): enemies use steering and separation, not physical contact with each other.
        [Test] public void EnemiesDoNotCollideWithEachOther() => AssertCollides("Enemy", "Enemy", false);
    }
}
