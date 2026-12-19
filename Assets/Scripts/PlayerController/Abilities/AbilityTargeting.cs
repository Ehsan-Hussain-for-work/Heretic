using System;
using UnityEngine;

// Shared helpers so every ability finds and damages enemies the same way.
public static class AbilityTargeting
{
    // Finds the living enemy that owns this collider, or null.
    // Only capsules count as an enemy's body: the sphere and box colliders are
    // the bomber's detection areas and the knight's weapon.
    public static Component GetLivingEnemy(Collider collider)
    {
        if (!(collider is CapsuleCollider)) return null;

        AIController skeleton = collider.GetComponentInParent<AIController>();
        if (skeleton != null) return skeleton.isDead ? null : skeleton;

        AIControllerBomber bomber = collider.GetComponentInParent<AIControllerBomber>();
        if (bomber != null) return bomber.isDead ? null : bomber;

        AIControllerKnight knight = collider.GetComponentInParent<AIControllerKnight>();
        if (knight != null) return knight.isDead ? null : knight;

        AIControllerMegumin megumin = collider.GetComponentInParent<AIControllerMegumin>();
        if (megumin != null) return megumin.isDead ? null : megumin;

        AIControllerKudegra kudegra = collider.GetComponentInParent<AIControllerKudegra>();
        if (kudegra != null) return kudegra.isDead ? null : kudegra;

        AIControllerUltron ultron = collider.GetComponentInParent<AIControllerUltron>();
        if (ultron != null) return ultron.isDead ? null : ultron;

        return null;
    }

    public static void Damage(Component enemy, int damage)
    {
        if (enemy is AIController skeleton) skeleton.TakeDamage(damage);
        else if (enemy is AIControllerBomber bomber) bomber.TakeDamage(damage);
        else if (enemy is AIControllerKnight knight) knight.TakeDamage(damage);
        else if (enemy is AIControllerMegumin megumin) megumin.TakeDamage(damage);
        else if (enemy is AIControllerKudegra kudegra) kudegra.TakeDamage(damage);
        else if (enemy is AIControllerUltron ultron) ultron.TakeDamage(damage);
    }

    // Sweeps a sphere forward and returns true if it hit an enemy or something solid.
    // "enemy" is null when it hit scenery. Enemy colliders are triggers, so triggers
    // have to be included here and the irrelevant ones skipped.
    public static bool Sweep(Vector3 origin, Vector3 direction, float radius, float range,
        Transform caster, out float distance, out Component enemy)
    {
        RaycastHit[] hits = Physics.SphereCastAll(origin, radius, direction, range,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide);
        Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        foreach (RaycastHit hit in hits)
        {
            if (caster != null && hit.transform.IsChildOf(caster)) continue;

            enemy = GetLivingEnemy(hit.collider);
            if (enemy != null || !hit.collider.isTrigger)
            {
                distance = hit.distance;
                return true;
            }
        }

        distance = range;
        enemy = null;
        return false;
    }
}
