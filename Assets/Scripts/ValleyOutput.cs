using UnityEngine;

[RequireComponent(typeof(Camera))]
public sealed class ValleyOutput : MonoBehaviour
{
    public RenderTexture scene;
    void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        Graphics.Blit(scene ? scene : source, destination);
    }
}
