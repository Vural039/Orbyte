using System;
using System.Collections.Generic;

namespace Orbyte
{
    public enum ObjType { Small, Big, Fixed, Repulsor, Asteroid, BlackHole }
    public enum SimResult { Flying, Goal, Crash, Swallowed, Lost, Timeout }

    [Serializable]
    public struct SimBody
    {
        public ObjType type;
        public float x, y;
        public SimBody(ObjType type, float x, float y) { this.type = type; this.x = x; this.y = y; }
    }

    public class Sim
    {
        public const float Dt = 0.02f;
        public const float MaxTime = 15f;
        public const float ShipRadius = 0.25f;
        public const float GoalRadius = 0.7f;      // görsel boyut
        public const float GoalCatchRadius = 1.05f; // gemi merkezi bu mesafeye girince bölüm biter; gövdenin değmesi yeter
        public const float CrystalRadius = 0.35f;
        public const float PortalRadius = 0.45f;
        public const float HalfWidth = 4.5f;
        public const float Bottom = -5.6f;
        public const float Top = 6.6f;

        static readonly float[] Mass = { 5f, 15f, 10f, -8f, 0f, 26f };
        static readonly float[] Radii = { 0.45f, 0.8f, 0.65f, 0.5f, 0.5f, 0.6f };
        static readonly float[] Influence = { 2.2f, 3.4f, 2.8f, 2.6f, 0f, 3.4f };

        public static float RadiusOf(ObjType t) => Radii[(int)t];
        public static float InfluenceOf(ObjType t) => Influence[(int)t];

        public float x, y, vx, vy, time;
        public bool crystalTaken, usedPortal, teleported;
        public SimResult result;

        readonly List<SimBody> bodies;
        readonly float goalX, goalY, crystalX, crystalY, inX, inY, outX, outY;
        readonly bool hasPortal;

        public Sim(List<SimBody> bodies, float sx, float sy, float angleDeg, float speed,
            float goalX, float goalY, float crystalX, float crystalY,
            bool hasPortal, float inX, float inY, float outX, float outY)
        {
            this.bodies = bodies;
            x = sx; y = sy;
            float a = angleDeg * (float)Math.PI / 180f;
            vx = (float)Math.Cos(a) * speed;
            vy = (float)Math.Sin(a) * speed;
            this.goalX = goalX; this.goalY = goalY;
            this.crystalX = crystalX; this.crystalY = crystalY;
            this.hasPortal = hasPortal;
            this.inX = inX; this.inY = inY; this.outX = outX; this.outY = outY;
        }

        public SimResult Step()
        {
            if (result != SimResult.Flying) return result;
            teleported = false;
            float ax = 0f, ay = 0f;
            for (int i = 0; i < bodies.Count; i++)
            {
                SimBody b = bodies[i];
                float dx = b.x - x, dy = b.y - y;
                float d = (float)Math.Sqrt(dx * dx + dy * dy);
                if (d < Radii[(int)b.type] + ShipRadius)
                    return result = b.type == ObjType.BlackHole ? SimResult.Swallowed : SimResult.Crash;
                if (d > Influence[(int)b.type]) continue;
                float k = Mass[(int)b.type] / (d * d * d);
                ax += dx * k;
                ay += dy * k;
            }
            vx += ax * Dt; vy += ay * Dt;
            x += vx * Dt; y += vy * Dt;
            time += Dt;

            if (!crystalTaken && Near(crystalX, crystalY, CrystalRadius + ShipRadius)) crystalTaken = true;
            if (hasPortal && !usedPortal && Near(inX, inY, PortalRadius))
            {
                x = outX; y = outY;
                usedPortal = teleported = true;
            }
            if (Near(goalX, goalY, GoalCatchRadius)) return result = SimResult.Goal;
            if (x < -HalfWidth || x > HalfWidth || y < Bottom || y > Top) return result = SimResult.Lost;
            if (time >= MaxTime) return result = SimResult.Timeout;
            return result;
        }

        bool Near(float px, float py, float r)
        {
            float dx = px - x, dy = py - y;
            return dx * dx + dy * dy < r * r;
        }
    }
}
