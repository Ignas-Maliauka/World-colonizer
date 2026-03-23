using UnityEngine;
[CreateAssetMenu(fileName = "NewResource", menuName = "New Resource")]
public class Resource : ScriptableObject
{
    public string resourceName;
    public Sprite sprite;
    public int amount;
}
