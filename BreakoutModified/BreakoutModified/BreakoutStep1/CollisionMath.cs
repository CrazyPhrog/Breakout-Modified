using System;

namespace BreakoutStep1
{
    public static class CollisionMath
    {
        // Sweep a moving AABB against a stationary rectangle.
        // px/py are ball top-left; dx/dy are displacement for this update.
        // Expanding the target by the ball size turns this into a point/box test.
        public static bool Sweep(float px, float py, float dx, float dy,
            float width, float height, float left, float top, float right, float bottom,
            out float fraction, out float nx, out float ny)
        {
            fraction = 0; nx = ny = 0;
            left -= width; top -= height;
            float xEntry, xExit, yEntry, yExit;
            if (Math.Abs(dx) < 0.0000001f)
            {
                if (px <= left || px >= right) return false;
                xEntry = float.NegativeInfinity; xExit = float.PositiveInfinity;
            }
            else
            {
                float a = (left - px) / dx, b = (right - px) / dx;
                xEntry = Math.Min(a, b); xExit = Math.Max(a, b);
            }
            if (Math.Abs(dy) < 0.0000001f)
            {
                if (py <= top || py >= bottom) return false;
                yEntry = float.NegativeInfinity; yExit = float.PositiveInfinity;
            }
            else
            {
                float a = (top - py) / dy, b = (bottom - py) / dy;
                yEntry = Math.Min(a, b); yExit = Math.Max(a, b);
            }

            float entry = Math.Max(xEntry, yEntry), exit = Math.Min(xExit, yExit);
            // Reject objects already inside or touching while moving away.
            if (entry < -0.000001f || entry > 1 || entry >= exit || exit < 0) return false;
            fraction = Math.Max(0, entry);
            if (Math.Abs(xEntry - yEntry) < 0.000001f)
            {
                nx = dx > 0 ? -1 : 1;
                ny = dy > 0 ? -1 : 1; // Corner: reflect both components.
            }
            else if (xEntry > yEntry) nx = dx > 0 ? -1 : 1;
            else ny = dy > 0 ? -1 : 1;
            return true;
        }
    }
}
