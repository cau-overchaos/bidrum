using UnityEngine;

namespace BidrumStar.Playing
{
    internal static class Easing
    {
        public static float QuadOut(float t) => t * (2 - t);

        public static float CircOut(float t) => Mathf.Sqrt((2 - t) * t);

        public static float ExpoOut(float t) => t >= 1 ? 1 : 1 - Mathf.Pow(2, -10 * t);

        public static float BounceInOut(float t)
        {
            return t < 0.5f ? (1 - BounceOut(1 - 2 * t)) / 2 : (1 + BounceOut(2 * t - 1)) / 2;
        }

        private static float BounceOut(float t)
        {
            const float n = 7.5625f;
            const float d = 2.75f;
            if (t < 1 / d)
            {
                return n * t * t;
            }

            if (t < 2 / d)
            {
                t -= 1.5f / d;
                return n * t * t + 0.75f;
            }

            if (t < 2.5f / d)
            {
                t -= 2.25f / d;
                return n * t * t + 0.9375f;
            }

            t -= 2.625f / d;
            return n * t * t + 0.984375f;
        }
    }
}
