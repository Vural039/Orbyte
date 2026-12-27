using UnityEngine;

namespace Orbyte
{
    /// Çarpma ve kristal için kısa ömürlü parçacıklar.
    public class Burst : MonoBehaviour
    {
        const float Life = 0.7f;
        SpriteRenderer[] parts;
        Vector2[] velocities;
        float age;

        public static void Spawn(Transform parent, Vector2 at, Color color, int count, float speed)
        {
            var b = new GameObject("Burst").AddComponent<Burst>();
            b.transform.SetParent(parent, false);
            b.transform.localPosition = at;
            b.parts = new SpriteRenderer[count];
            b.velocities = new Vector2[count];
            for (int i = 0; i < count; i++)
            {
                float a = (i + Random.value) / count * Mathf.PI * 2f;
                b.velocities[i] = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * speed * Random.Range(0.4f, 1f);
                var r = new GameObject("Part").AddComponent<SpriteRenderer>();
                r.transform.SetParent(b.transform, false);
                Ui.SetSprite(r, "nokta");
                r.sortingOrder = 11;
                r.color = i % 3 == 0 ? Color.white : color;
                r.transform.localScale = Vector3.one * (Random.Range(0.12f, 0.28f) / r.sprite.bounds.size.x);
                b.parts[i] = r;
            }
        }

        void Update()
        {
            age += Time.deltaTime;
            float left = 1f - age / Life;
            if (left <= 0f) { Destroy(gameObject); return; }
            for (int i = 0; i < parts.Length; i++)
            {
                parts[i].transform.localPosition += (Vector3)(velocities[i] * left * Time.deltaTime);
                Color c = parts[i].color;
                c.a = left;
                parts[i].color = c;
            }
        }
    }
}
