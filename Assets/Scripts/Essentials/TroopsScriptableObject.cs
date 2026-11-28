using UnityEngine;

[CreateAssetMenu(fileName = "TroopsScriptableObject", menuName = "Scriptable Objects/TroopsScriptableObject")]
public class TroopsScriptableObject : ScriptableObject
{
    public GameObject prefabs;
    public int Damage;
    public int Attspd;
    public int Range;
    public int Health;
    public int Cost;
    public int Mspeed;
}
