using UnityEngine;
[CreateAssetMenu(menuName="Hunter/Hunt settings")]
public class HuntSettings: ScriptableObject {
 [Header("Easy, Medium, Hard")]
 public int[] damage={5,10,20};
 public float[] attackRange={3,5,8};
 [Header("Hunting rewards")]
 [Min(0)]public int deer=100,boar=150;
}
