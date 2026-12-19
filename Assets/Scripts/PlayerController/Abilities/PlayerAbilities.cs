using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum AbilityType
{
    Fireball,   // unlocked on level 1
    LightDash, // unlocked on level 2
    SoulDrain   // unlocked on level 3
}

// E casts the selected ability, the scroll wheel cycles through the unlocked ones.
[RequireComponent(typeof(PlayerController), typeof(PlayerHealth))]
public class PlayerAbilities : MonoBehaviour
{
    public const int AbilityCount = 3;

    [Header("Controls")]
    [SerializeField] private KeyCode castKey = KeyCode.E;
    [SerializeField] private float scrollDelay = 0.12f; // stops one flick skipping abilities

    [Header("Casting")]
    [SerializeField] private float castHeight = 1.5f;

    [Header("Fireball")]
    [SerializeField] private float fireballCooldown = 4f;
    [SerializeField] private int fireballDamage = 40;
    [SerializeField] private int fireballSplashDamage = 20;
    [SerializeField] private float fireballSplashRadius = 3f;
    [SerializeField] private float fireballSpeed = 18f;
    [SerializeField] private float fireballRadius = 0.3f;
    [SerializeField] private float fireballRange = 40f;
    [SerializeField] private GameObject explosionPrefab;
    [SerializeField] private float explosionScale = 0.5f;

    [Header("Shadow Dash")]
    [SerializeField] private float dashCooldown = 3f;
    [SerializeField] private float dashDistance = 6f;
    [SerializeField] private float dashSpeed = 30f;

    [Header("Soul Drain")]
    [SerializeField] private float drainCooldown = 10f;
    [SerializeField] private int drainDamage = 30;
    [SerializeField] private int drainHeal = 30;
    [SerializeField] private float drainRange = 8f;
    [SerializeField] private float drainRadius = 0.3f;

    [Header("Effects")]
    [SerializeField] private Material glowMaterial;
    [SerializeField] private Color fireballColor = new Color(1f, 0.4f, 0.05f);
    [SerializeField] private Color dashColor = new Color(0.25f, 0.05f, 0.45f);
    [SerializeField] private Color drainColor = new Color(0.7f, 0.02f, 0.1f);

    private readonly float[] cooldowns = new float[AbilityCount];
    private PlayerController controller;
    private PlayerHealth health;
    private CapsuleCollider body;
    private TrailRenderer dashTrail;
    private Material fireballMaterial;
    private Material dashMaterial;
    private Material drainMaterial;
    private float nextScrollTime;

    public int UnlockedCount { get; private set; }
    public AbilityType Selected { get; private set; }

    public bool IsUnlocked(AbilityType ability) => (int)ability < UnlockedCount;
    public float CooldownRemaining(AbilityType ability) => cooldowns[(int)ability];

    void Awake()
    {
        controller = GetComponent<PlayerController>();
        health = GetComponent<PlayerHealth>();
        body = GetComponent<CapsuleCollider>();

        UnlockedCount = UnlockedInScene(SceneManager.GetActiveScene().name);

        fireballMaterial = MakeMaterial(fireballColor);
        dashMaterial = MakeMaterial(dashColor);
        drainMaterial = MakeMaterial(drainColor);
        CreateDashTrail();
    }

    void OnDestroy()
    {
        Destroy(fireballMaterial);
        Destroy(dashMaterial);
        Destroy(drainMaterial);
    }

    // Level_1_Scene unlocks 1 ability, Level_2_Scene 2, Level_3_Scene 3.
    // Any other scene (the test scenes) unlocks everything.
    private static int UnlockedInScene(string sceneName)
    {
        Match level = Regex.Match(sceneName, @"Level_(\d+)");
        return level.Success
            ? Mathf.Clamp(int.Parse(level.Groups[1].Value), 1, AbilityCount)
            : AbilityCount;
    }

    void Update()
    {
        if (Time.timeScale == 0f) return; // paused

        for (int i = 0; i < cooldowns.Length; i++)
            cooldowns[i] = Mathf.Max(cooldowns[i] - Time.deltaTime, 0f);

        dashTrail.emitting = controller.IsDashing;

        HandleScroll();

        if (Input.GetKeyDown(castKey)) TryCast(Selected);
    }

    private void HandleScroll()
    {
        float scroll = Input.mouseScrollDelta.y;
        if (Mathf.Approximately(scroll, 0f) || Time.time < nextScrollTime) return;

        nextScrollTime = Time.time + scrollDelay;
        int step = scroll > 0f ? 1 : -1;
        Selected = (AbilityType)(((int)Selected + step + UnlockedCount) % UnlockedCount);
    }

    private void TryCast(AbilityType ability)
    {
        if (!IsUnlocked(ability) || cooldowns[(int)ability] > 0f) return;

        // Dash is the only ability that works during a sword swing or block
        if (ability != AbilityType.LightDash && controller.IsBusy) return;

        switch (ability)
        {
            case AbilityType.Fireball:
                CastFireball();
                cooldowns[(int)ability] = fireballCooldown;
                break;
            case AbilityType.LightDash:
                if (CastDash()) cooldowns[(int)ability] = dashCooldown;
                break;
            case AbilityType.SoulDrain:
                CastSoulDrain();
                cooldowns[(int)ability] = drainCooldown;
                break;
        }
    }

    private Vector3 CastOrigin => transform.position + Vector3.up * castHeight;

    private void CastFireball()
    {
        GameObject ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ball.name = "Fireball";

        // Hits are found by sweeping, so the ball itself must not bump into anything
        Collider ballCollider = ball.GetComponent<Collider>();
        ballCollider.enabled = false;
        Destroy(ballCollider);

        ball.transform.position = CastOrigin;
        ball.transform.localScale = Vector3.one * fireballRadius * 2f;
        ball.GetComponent<MeshRenderer>().sharedMaterial = fireballMaterial;
        SetUpTrail(ball.AddComponent<TrailRenderer>(), fireballMaterial, fireballRadius * 1.6f, 0.2f);

        Light glow = ball.AddComponent<Light>();
        glow.type = LightType.Point;
        glow.color = fireballColor;
        glow.range = 8f;
        glow.intensity = 6f;

        ball.AddComponent<FireballProjectile>().Launch(transform, transform.forward,
            fireballSpeed, fireballRadius, fireballRange,
            fireballDamage, fireballSplashDamage, fireballSplashRadius,
            explosionPrefab, explosionScale);
    }

    // Returns false if a wall is right in the way, so the cooldown isn't wasted
    private bool CastDash()
    {
        Vector3 direction = transform.forward * Input.GetAxisRaw("Vertical")
                          + transform.right * Input.GetAxisRaw("Horizontal");
        direction.y = 0f;
        direction = direction.sqrMagnitude > 0.01f ? direction.normalized : transform.forward;

        float distance = ClearDashDistance(direction);
        if (distance < 0.5f) return false;

        controller.StartDash(direction, distance, dashSpeed);
        return true;
    }

    private float ClearDashDistance(Vector3 direction)
    {
        const float gap = 0.1f;

        Vector3 center = transform.TransformPoint(body.center);
        Vector3 toCap = Vector3.up * Mathf.Max(body.height / 2f - body.radius, 0f);

        RaycastHit[] hits = Physics.CapsuleCastAll(center - toCap, center + toCap, body.radius * 0.9f,
            direction, dashDistance + gap, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);

        float distance = dashDistance;
        foreach (RaycastHit hit in hits)
        {
            if (hit.transform.IsChildOf(transform)) continue;
            if (AbilityTargeting.GetLivingEnemy(hit.collider) != null) continue;
            distance = Mathf.Min(distance, hit.distance - gap);
        }

        return distance;
    }

    private void CastSoulDrain()
    {
        bool hit = AbilityTargeting.Sweep(CastOrigin, transform.forward, drainRadius, drainRange,
            transform, out float distance, out Component enemy);

        if (hit && enemy != null)
        {
            AbilityTargeting.Damage(enemy, drainDamage);
            health.Heal(drainHeal);
        }

        DrawDrainBeam(CastOrigin + transform.forward * distance, enemy != null);
    }

    private void DrawDrainBeam(Vector3 end, bool drained)
    {
        GameObject beam = new GameObject("Soul Drain Beam");
        LineRenderer line = beam.AddComponent<LineRenderer>();
        line.sharedMaterial = drainMaterial;
        line.positionCount = 2;
        line.SetPosition(0, CastOrigin);
        line.SetPosition(1, end);
        line.startWidth = 0.05f;
        line.endWidth = drained ? 0.35f : 0.05f; // a miss is only a thin line
        Destroy(beam, drained ? 0.3f : 0.12f);
    }

    private void CreateDashTrail()
    {
        GameObject trail = new GameObject("Dash Trail");
        trail.transform.SetParent(transform, false);
        trail.transform.localPosition = Vector3.up * castHeight;
        dashTrail = trail.AddComponent<TrailRenderer>();
        SetUpTrail(dashTrail, dashMaterial, 1.2f, 0.3f);
        dashTrail.emitting = false;
    }

    private static void SetUpTrail(TrailRenderer trail, Material material, float width, float time)
    {
        trail.sharedMaterial = material;
        trail.startWidth = width;
        trail.endWidth = 0f;
        trail.time = time;
    }

    private Material MakeMaterial(Color color)
    {
        Material material = new Material(glowMaterial);
        material.color = color;
        return material;
    }
}
