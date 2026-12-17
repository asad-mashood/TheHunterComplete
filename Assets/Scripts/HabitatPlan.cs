using UnityEngine;

[CreateAssetMenu(menuName="Hunter/Habitat plan")]
public class HabitatPlan : ScriptableObject {
 public string location;
 [Tooltip("Use editable Jungle scene markers instead of the position arrays below.")]
 public bool useSceneMarkers;
 public Vector2 entry;
 public Vector2[] animals=new Vector2[7],caretakers=new Vector2[5];
 public float startYawDegrees;
 [Range(0,360)] public float windDegrees;
 [Range(.5f,1.5f)] public float detectionScale=1;
 [Range(10,75)] public float sunAltitude=49;
 public AudioClip weather;
}
