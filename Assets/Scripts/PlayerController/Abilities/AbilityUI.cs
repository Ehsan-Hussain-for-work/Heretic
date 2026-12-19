using TMPro;
using UnityEngine;

// Fills the Ability 1/2/3 slots on the HUD.
[RequireComponent(typeof(PlayerAbilities))]
public class AbilityUI : MonoBehaviour
{
    // In unlock order: Fireball, Shadow Dash, Soul Drain
    [SerializeField] private TextMeshProUGUI[] slots;

    [SerializeField] private Color selectedColor = new Color(1f, 0.8f, 0.2f);
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color lockedColor = new Color(1f, 1f, 1f, 0.35f);

    private static readonly string[] Names = { "Fireball", "Light Dash", "Soul Drain" };
    private PlayerAbilities abilities;

    void Awake()
    {
        abilities = GetComponent<PlayerAbilities>();
    }

    void Update()
    {
        for (int i = 0; i < slots.Length && i < Names.Length; i++)
        {
            if (slots[i] != null) DrawSlot(slots[i], (AbilityType)i);
        }
    }

    private void DrawSlot(TextMeshProUGUI slot, AbilityType ability)
    {
        if (!abilities.IsUnlocked(ability))
        {
            slot.text = "Locked";
            slot.color = lockedColor;
            return;
        }

        bool selected = abilities.Selected == ability;
        float remaining = abilities.CooldownRemaining(ability);
        string state = remaining > 0f ? $"{remaining:0.0}s" : "ready";

        slot.text = $"{(selected ? "> " : "")}{Names[(int)ability]} {state}";
        slot.color = selected ? selectedColor : normalColor;
    }
}
