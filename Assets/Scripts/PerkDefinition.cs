using UnityEngine;

[CreateAssetMenu(menuName = "RPG/Perk")]
public class PerkDefinition : ScriptableObject
{
    public string displayName;
    public Requirement[] requirements;
}
