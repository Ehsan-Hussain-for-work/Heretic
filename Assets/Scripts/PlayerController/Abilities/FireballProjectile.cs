using System.Collections.Generic;
using UnityEngine;

// Flies straight ahead and explodes on the first enemy or wall it touches.
public class FireballProjectile : MonoBehaviour
{
    private Transform caster;
    private Vector3 direction;
    private float speed;
    private float radius;
    private float rangeLeft;
    private int directDamage;
    private int splashDamage;
    private float splashRadius;
    private GameObject explosionPrefab;
    private float explosionScale;

    public void Launch(Transform caster, Vector3 direction, float speed, float radius, float range,
        int directDamage, int splashDamage, float splashRadius,
        GameObject explosionPrefab, float explosionScale)
    {
        this.caster = caster;
        this.direction = direction;
        this.speed = speed;
        this.radius = radius;
        this.rangeLeft = range;
        this.directDamage = directDamage;
        this.splashDamage = splashDamage;
        this.splashRadius = splashRadius;
        this.explosionPrefab = explosionPrefab;
        this.explosionScale = explosionScale;
    }

    void Update()
    {
        float step = Mathf.Min(speed * Time.deltaTime, rangeLeft);
        if (step <= 0f) return; // paused

        // Sweep the whole step so a fast fireball can't skip through a wall
        bool hit = AbilityTargeting.Sweep(transform.position, direction, radius, step,
            caster, out float distance, out Component enemy);

        transform.position += direction * distance;

        if (hit)
        {
            Explode(enemy);
            return;
        }

        rangeLeft -= step;
        if (rangeLeft <= 0f) Destroy(gameObject);
    }

    private void Explode(Component directTarget)
    {
        if (directTarget != null)
            AbilityTargeting.Damage(directTarget, directDamage);

        HashSet<Component> alreadyHit = new HashSet<Component>();
        if (directTarget != null) alreadyHit.Add(directTarget);

        Collider[] nearby = Physics.OverlapSphere(transform.position, splashRadius,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide);

        foreach (Collider other in nearby)
        {
            Component enemy = AbilityTargeting.GetLivingEnemy(other);
            if (enemy == null || alreadyHit.Contains(enemy)) continue;
            if (WallBetween(other.bounds.center)) continue;

            alreadyHit.Add(enemy);
            AbilityTargeting.Damage(enemy, splashDamage);
        }

        SpawnExplosionEffect();
        Destroy(gameObject);
    }

    private bool WallBetween(Vector3 target)
    {
        int walls = Physics.DefaultRaycastLayers & ~(1 << caster.gameObject.layer);
        return Physics.Linecast(transform.position, target, walls, QueryTriggerInteraction.Ignore);
    }

    private void SpawnExplosionEffect()
    {
        if (explosionPrefab == null) return;

        GameObject effect = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        effect.transform.localScale *= explosionScale;

        // The shared explosion prefab loops, so make this copy play once
        foreach (ParticleSystem particles in effect.GetComponentsInChildren<ParticleSystem>())
        {
            ParticleSystem.MainModule main = particles.main;
            main.loop = false;
        }

        Destroy(effect, 3f);
    }
}
