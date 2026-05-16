using UnityEngine;

[CreateAssetMenu(fileName = "NewPlayerModifier", menuName = "New Player Modifier")]
public class PlayerModifier : ScriptableObject
{
    public string modifierName;
    public ModifierType modifierType;
    public float value = 0;
        
}
public enum ModifierType
{
    newAbility,
    statChange,
    none,
}
