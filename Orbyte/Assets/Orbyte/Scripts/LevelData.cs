using System;
using System.Collections.Generic;
using UnityEngine;

namespace Orbyte
{
    [Serializable]
    public class PlacedObject
    {
        public ObjType type;
        public Vector2 position;
        public bool movable;
        public Vector2 solutionPosition;
    }

    [Serializable]
    public class SolutionItem
    {
        public ObjType type;
        public Vector2 position;
    }

    [CreateAssetMenu(menuName = "Orbyte/Bölüm", fileName = "Level00")]
    public class LevelData : ScriptableObject
    {
        [TextArea] public string tutorial;
        public Vector2 shipStart;
        public float shipAngle = 90f;
        public float shipSpeed = 3f;
        public Vector2 goal;
        public Vector2 crystal;
        public bool hasPortal;
        public Vector2 portalIn;
        public Vector2 portalOut;
        public List<PlacedObject> objects = new List<PlacedObject>();
        public int smallCount;
        public int bigCount;
        public int repulsorCount;
        public int parPlanets = 1;
        public List<SolutionItem> solution = new List<SolutionItem>();

        public int CountOf(ObjType t) => t == ObjType.Small ? smallCount : t == ObjType.Big ? bigCount : t == ObjType.Repulsor ? repulsorCount : 0;

        public Sim CreateSim(List<SimBody> bodies) => new Sim(bodies, shipStart.x, shipStart.y, shipAngle, shipSpeed,
            goal.x, goal.y, crystal.x, crystal.y, hasPortal, portalIn.x, portalIn.y, portalOut.x, portalOut.y);

        public List<SimBody> SolutionBodies()
        {
            var list = new List<SimBody>();
            foreach (var o in objects)
            {
                Vector2 p = o.movable ? o.solutionPosition : o.position;
                list.Add(new SimBody(o.type, p.x, p.y));
            }
            foreach (var s in solution) list.Add(new SimBody(s.type, s.position.x, s.position.y));
            return list;
        }
    }
}
