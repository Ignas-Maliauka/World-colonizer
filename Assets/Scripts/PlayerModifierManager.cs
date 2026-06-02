using Mono.Cecil;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class PlayerModifierManager : MonoBehaviour
{
    public static PlayerModifierManager instance { get; private set; }



    [Header("Player Modifiers")]
    public Dictionary<ModifierType, float> modifiers = new Dictionary<ModifierType, float>();

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(instance);
        }
        else
        {
            instance = this;
        }
    }

    public void addModifier(ModifierType modifierType, float modifierValue)
    {
        modifiers.Add(modifierType, modifierValue);
    }
    public float getModifier(ModifierType modifierType)
    {
        return modifiers.TryGetValue(modifierType, out float value) ? value : 1f;
    }
}
public enum ModifierType
{
    MiningSpeed,
    MiningLevel,
    None
}