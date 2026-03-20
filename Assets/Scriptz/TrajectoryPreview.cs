    using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class TrajectoryPreview : MonoBehaviour
{
    [Header("Referanslar")]
    public BallSpawner ballSpawner;

    [Header("Ayarlar")]
    public int maxPoints = 200;
    public float timeStep = 0.02f;
    public int maxBounces = 5;
    public float ballRadius = 1f;
    public LayerMask collisionMask;
    private GravityBall[] gravityBalls;


    private LineRenderer lr;

    void Awake()
    {
        lr = GetComponent<LineRenderer>();
        lr.positionCount = 0;
        lr.startWidth = 0.05f;
        lr.endWidth = 0.05f;
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startColor = new Color(1f, 1f, 1f, 0.8f);
        lr.endColor = new Color(1f, 1f, 1f, 0.2f);
        lr.textureMode = LineTextureMode.Tile;
    }

    void Update()
    {
        // GravityBall listesini her frame güncelle (yeni obje eklenebilir)
        gravityBalls = FindObjectsOfType<GravityBall>();

        if (ballSpawner.haveBall)
            DrawTrajectory(ballSpawner.transform.position, Vector2.right * 10f);
        else
            lr.positionCount = 0;
    }
    // void Update()
    // {
    //     // Her frame tüm collider'ları listele
    //     Collider2D[] all = Physics2D.OverlapAreaAll(
    //         new Vector2(-100, -100), 
    //         new Vector2(100, 100)
    //     );

    //     foreach (var c in all)
    //         Debug.Log("Collider bulundu: " + c.name + " | Layer: " + LayerMask.LayerToName(c.gameObject.layer));
    // }
    void DrawTrajectory(Vector2 startPos, Vector2 startVelocity)
{
    var points = new System.Collections.Generic.List<Vector3>();
    Vector2 pos = startPos;
    Vector2 vel = startVelocity;
    float dt = Time.fixedDeltaTime; 

    // Topun Rigidbody değerlerini çek (Kütle ve Damping çok önemli!)
    // Not: BallSpawner'dan gerçek topun Rigidbody'sine eriştiğini varsayıyorum
    Rigidbody2D rb = ballSpawner.ballPrefab.GetComponent<Rigidbody2D>(); 
    float mass = rb.mass;
    float damping = rb.linearDamping; 

    points.Add(pos);

    // Kamera sınırlarını bir kez hesapla
    Camera cam = Camera.main;
    Rect camBounds = GetCameraBounds(cam);

    for (int i = 0; i < maxPoints; i++)
    {
        Vector2 totalGravityForce = Vector2.zero;

        foreach (GravityBall gb in gravityBalls)
        {
            float distance = Vector2.Distance(gb.transform.position, pos);
            if (distance < gb.pullRadius && distance > 0.1f)
            {
                Vector2 direction = (Vector2)gb.transform.position - pos;
                float forceMagnitude = gb.gravityStrength / (distance * distance);
                totalGravityForce += direction.normalized * forceMagnitude;
            }
        }

        // --- UNITY FİZİK ADIMLARI ---
        // 1. İvme: a = F / m
        Vector2 acceleration = totalGravityForce / mass;

        // 2. Hız: v = v + a * dt
        vel += acceleration * dt;

        // 3. Linear Damping (Bükülmeyi asıl bu eşitler!)
        vel *= (1f / (1f + damping * dt));

        // 4. Pozisyon: p = p + v * dt
        pos += vel * dt;
        // ----------------------------

        points.Add(pos);

        if (!camBounds.Contains(pos)) break;
    }

    lr.positionCount = points.Count;
    lr.SetPositions(points.ToArray());
}

// Yardımcı metod
Rect GetCameraBounds(Camera cam) {
    Vector3 min = cam.ViewportToWorldPoint(new Vector3(0, 0, 0));
    Vector3 max = cam.ViewportToWorldPoint(new Vector3(1, 1, 0));
    return new Rect(min.x - 1f, min.y - 1f, max.x - min.x + 2f, max.y - min.y + 2f);
}
}