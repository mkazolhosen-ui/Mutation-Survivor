using UnityEngine;

namespace MutationSurvivor.Gameplay.Planar
{
    /// <summary>
    /// Pure, static, side-effect-free conversions between gameplay (planar) coordinates and Unity world coordinates
    /// (P18, P23). Gameplay rules use <see cref="Vector2"/> where x = world X and y = world Z. The ground plane is
    /// Y = 0 (1 unit = 1 metre). Only adapters (MonoBehaviours) convert; rules never touch Vector3.
    /// Name planar variables with a "Planar" suffix where x/y versus X/Z could be confused.
    /// </summary>
    public static class GroundPlane
    {
        /// <summary>Y of the ground plane.</summary>
        public const float GroundY = 0f;

        private const float ParallelEpsilon = 1e-6f;

        /// <summary>Planar (x, y) becomes world (x, <paramref name="y"/>, y).</summary>
        public static Vector3 ToWorld(Vector2 planar, float y = GroundY) => new Vector3(planar.x, y, planar.y);

        /// <summary>World (x, y, z) becomes planar (x, z). Height is dropped.</summary>
        public static Vector2 ToPlanar(Vector3 world) => new Vector2(world.x, world.z);

        /// <summary>Distance on the XZ plane; the Y difference is ignored.</summary>
        public static float PlanarDistance(Vector3 a, Vector3 b) => Mathf.Sqrt(PlanarSqrDistance(a, b));

        /// <summary>Squared distance on the XZ plane; the Y difference is ignored.</summary>
        public static float PlanarSqrDistance(Vector3 a, Vector3 b)
        {
            float dx = a.x - b.x;
            float dz = a.z - b.z;
            return dx * dx + dz * dz;
        }

        /// <summary>
        /// Intersects the ray with the horizontal plane Y = <paramref name="planeY"/> and returns the hit as a planar point.
        /// Returns false when the ray is parallel to the plane or the plane lies behind the ray origin.
        /// Pure math: no physics query is used (works for orthographic camera rays, whose origins differ per pixel).
        /// </summary>
        public static bool TryIntersectRay(Vector3 origin, Vector3 direction, out Vector2 planar, float planeY = GroundY)
        {
            planar = default;
            if (Mathf.Abs(direction.y) < ParallelEpsilon) return false;
            float t = (planeY - origin.y) / direction.y;
            if (t < 0f) return false;
            planar = new Vector2(origin.x + direction.x * t, origin.z + direction.z * t);
            return true;
        }

        /// <inheritdoc cref="TryIntersectRay(Vector3, Vector3, out Vector2, float)"/>
        public static bool TryIntersectRay(Ray ray, out Vector2 planar, float planeY = GroundY)
            => TryIntersectRay(ray.origin, ray.direction, out planar, planeY);
    }
}
