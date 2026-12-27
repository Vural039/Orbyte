using System.Collections.Generic;
using UnityEngine;

namespace Orbyte
{
    public class Piece
    {
        public ObjType type;
        public bool movable, fromInventory;
        public Vector2 position;
        public Transform root;
        public SpriteRenderer body, ring;
    }

    public class Board : MonoBehaviour
    {
        static readonly string[] Sprites = { "gezegen_kucuk", "gezegen_buyuk", "gezegen_sabit", "gezegen_itici", "asteroit", "kara_delik" };
        static readonly float[] ArtRadius = { 40f, 68f, 58f, 44f, 58f, 50f };
        static readonly string[] RingColors = { "4fd9c4", "ffb347", "8d9bc4", "ff5fa2", "ffffff", "ff6b35" };

        public LevelData level;
        public readonly List<Piece> pieces = new List<Piece>();
        public Transform ship;
        public GameObject crystal;

        readonly List<SpriteRenderer> dots = new List<SpriteRenderer>();
        Transform goal, arrow;
        SpriteRenderer shipBody;
        string face = "";
        readonly List<LineRenderer> trail = new List<LineRenderer>(), oldTrail = new List<LineRenderer>();
        Material lineMaterial;

        public static string SpriteOf(ObjType t) => Sprites[(int)t];

        public void Load(LevelData data)
        {
            level = data;
            lineMaterial = new Material(Shader.Find("Sprites/Default"));
            goal = Make("solucan_deligi", data.goal, Sim.GoalRadius / 82f, 1);
            crystal = Make("kristal", data.crystal, 0.0042f, 2).gameObject;
            if (data.hasPortal)
            {
                Make("delik_giris", data.portalIn, Sim.PortalRadius / 50f, 1);
                Make("delik_cikis", data.portalOut, Sim.PortalRadius / 50f, 1);
            }
            foreach (var o in data.objects) Add(o.type, o.position, o.movable, false);
            ship = Make("uzay_gemisi", data.shipStart, 0.0062f, 10);
            shipBody = ship.GetComponent<SpriteRenderer>();
            arrow = Make("ok", data.shipStart, 1f, 9);
            arrow.localScale = Vector3.one * (0.8f / arrow.GetComponent<SpriteRenderer>().sprite.bounds.size.x);
            arrow.GetComponent<SpriteRenderer>().color = Ui.Yellow;
            arrow.localRotation = Quaternion.Euler(0f, 0f, data.shipAngle);
            for (int i = 0; i < 2; i++)
            {
                float y = i == 0 ? Sim.Bottom : Sim.Top;
                var edge = Line(new Color(1f, 1f, 1f, 0.12f), 0);
                edge.positionCount = 2;
                edge.SetPosition(0, new Vector3(-Sim.HalfWidth, y));
                edge.SetPosition(1, new Vector3(Sim.HalfWidth, y));
            }
        }

        public Piece Add(ObjType type, Vector2 position, bool movable, bool fromInventory)
        {
            var p = new Piece { type = type, movable = movable, fromInventory = fromInventory };
            p.root = new GameObject(type.ToString()).transform;
            p.root.SetParent(transform, false);
            p.body = Make(Sprites[(int)type], Vector2.zero, Sim.RadiusOf(type) / ArtRadius[(int)type], 3).GetComponent<SpriteRenderer>();
            p.body.transform.SetParent(p.root, false);
            float influence = Sim.InfluenceOf(type);
            if (influence > 0f)
            {
                p.ring = Make("halka", Vector2.zero, 1f, 0).GetComponent<SpriteRenderer>();
                p.ring.transform.SetParent(p.root, false);
                p.ring.transform.localScale = Vector3.one * (influence * 2f / p.ring.sprite.bounds.size.x);
            }
            Move(p, position);
            Highlight(p, false, true);
            pieces.Add(p);
            return p;
        }

        public void Remove(Piece p)
        {
            pieces.Remove(p);
            Destroy(p.root.gameObject);
        }

        public void Move(Piece p, Vector2 position)
        {
            p.position = position;
            p.root.localPosition = position;
        }

        public void Highlight(Piece p, bool active, bool valid)
        {
            p.body.color = valid ? Color.white : new Color(1f, 0.35f, 0.35f, 0.8f);
            if (p.ring == null) return;
            Color c = Ui.Hex(RingColors[(int)p.type]);
            c.a = active ? 0.9f : 0.35f;
            p.ring.color = c;
        }

        public bool Valid(Piece p, Vector2 at)
        {
            float r = Sim.RadiusOf(p.type);
            if (Mathf.Abs(at.x) + r > Sim.HalfWidth || at.y - r < Sim.Bottom || at.y + r > Sim.Top) return false;
            if (Vector2.Distance(at, level.shipStart) < r + 0.6f || Vector2.Distance(at, level.goal) < r + Sim.GoalRadius) return false;
            if (level.hasPortal && (Vector2.Distance(at, level.portalIn) < r + Sim.PortalRadius ||
                Vector2.Distance(at, level.portalOut) < r + Sim.PortalRadius)) return false;
            foreach (var o in pieces)
                if (o != p && Vector2.Distance(at, o.position) < r + Sim.RadiusOf(o.type)) return false;
            return true;
        }

        /// movable false: sabit cisimler; yalnızca çekim alanını göstermek için seçilir.
        public Piece Pick(Vector2 at, bool movable = true)
        {
            Piece best = null;
            float bestDistance = float.MaxValue;
            foreach (var p in pieces)
            {
                float d = Vector2.Distance(at, p.position);
                if (p.movable != movable || d > Mathf.Max(Sim.RadiusOf(p.type) + 0.25f, 0.75f) || d > bestDistance) continue;
                best = p;
                bestDistance = d;
            }
            return best;
        }

        public int Used(ObjType t)
        {
            int n = 0;
            foreach (var p in pieces) if (p.fromInventory && p.type == t) n++;
            return n;
        }

        public int UsedTotal() => Used(ObjType.Small) + Used(ObjType.Big) + Used(ObjType.Repulsor);

        public Sim CreateSim()
        {
            var bodies = new List<SimBody>();
            foreach (var p in pieces) bodies.Add(new SimBody(p.type, p.position.x, p.position.y));
            return level.CreateSim(bodies);
        }

        public void ShowPreview(bool full)
        {
            Sim sim = CreateSim();
            int used = 0, steps = full ? 750 : 60;
            for (int i = 1; i <= steps && sim.Step() == SimResult.Flying; i++)
            {
                if (i % 6 != 0) continue;
                if (used == dots.Count) dots.Add(Make("nokta", Vector2.zero, 1f, 6).GetComponent<SpriteRenderer>());
                var d = dots[used++];
                d.gameObject.SetActive(true);
                d.transform.localPosition = new Vector3(sim.x, sim.y);
                d.transform.localScale = Vector3.one * (0.13f / d.sprite.bounds.size.x);
                d.color = full ? new Color(1f, 0.88f, 0.4f, 0.9f) : new Color(1f, 1f, 1f, 1f - (float)i / steps);
            }
            HidePreview(used);
        }

        public void HidePreview(int from = 0)
        {
            for (int i = from; i < dots.Count; i++) dots[i].gameObject.SetActive(false);
        }

        /// Yeni bir iz parçası başlatır; küçük solucan deliğinden geçince de çağrılır ki iki uç çizgiyle birleşmesin.
        public void StartTrail() => trail.Add(Line(new Color(1f, 1f, 1f, 0.75f), 5));

        public void ExtendTrail(Vector2 p)
        {
            LineRenderer l = trail[trail.Count - 1];
            l.positionCount++;
            l.SetPosition(l.positionCount - 1, p);
        }

        public void ArchiveTrail()
        {
            foreach (var l in oldTrail) Destroy(l.gameObject);
            oldTrail.Clear();
            foreach (var l in trail)
            {
                l.startColor = l.endColor = new Color(1f, 1f, 1f, 0.2f);
                l.sortingOrder = 4;
                oldTrail.Add(l);
            }
            trail.Clear();
        }

        /// Gemi camındaki uzaylının yüzü: "", "_mutlu", "_saskin" veya "_uzgun".
        public void SetFace(string suffix)
        {
            if (face == suffix) return;
            face = suffix;
            Ui.SetSprite(shipBody, "uzay_gemisi" + suffix);
        }

        public void ShowArrow(bool on) => arrow.gameObject.SetActive(on);

        public bool NearDanger(Vector2 at)
        {
            foreach (var p in pieces)
                if (Vector2.Distance(at, p.position) < Sim.RadiusOf(p.type) + 0.9f) return true;
            return false;
        }

        public void Explode(Vector2 at, Color color, int count, float speed) => Burst.Spawn(transform, at, color, count, speed);

        void Update()
        {
            if (goal == null) return;
            goal.Rotate(0f, 0f, 40f * Time.deltaTime);
            float angle = level.shipAngle * Mathf.Deg2Rad;
            arrow.localPosition = level.shipStart + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (1.15f + 0.08f * Mathf.Sin(Time.time * 5f));
            crystal.transform.localPosition = level.crystal + Vector2.up * (Mathf.Sin(Time.time * 3f) * 0.05f);
        }

        Transform Make(string sprite, Vector2 position, float unitsPerArtPixel, int order)
        {
            var r = new GameObject(sprite).AddComponent<SpriteRenderer>();
            Ui.SetSprite(r, sprite);
            r.sortingOrder = order;
            r.transform.SetParent(transform, false);
            r.transform.localPosition = position;
            r.transform.localScale = Vector3.one * (unitsPerArtPixel * r.sprite.pixelsPerUnit / 5f);
            return r.transform;
        }

        LineRenderer Line(Color color, int order)
        {
            var l = new GameObject("Line").AddComponent<LineRenderer>();
            l.transform.SetParent(transform, false);
            l.sharedMaterial = lineMaterial;
            l.useWorldSpace = false;
            l.startWidth = l.endWidth = 0.05f;
            l.startColor = l.endColor = color;
            l.sortingOrder = order;
            l.positionCount = 0;
            return l;
        }
    }
}
