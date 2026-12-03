using UnityEngine;

[CreateAssetMenu(fileName = "TroopsScriptableObject", menuName = "Scriptable Objects/TroopsScriptableObject")]
public class TroopsScriptableObject : ScriptableObject
{
    public GameObject prefabs;
    public int MinDamage;
    public int MaxDamage;
    public float Attspd;
    public float attCooldown;
    public float attackRange;
    public float detectRange;
    public float loseRange;
    public float stopDistance;
    public int Health;
    public int Cost;
    public float Mspeed;
    public float bodyTurnSpeed;
    public float turretTurnSpeed;
    public float spriteAngleOffset;
    public float bulletSpeed;
}
