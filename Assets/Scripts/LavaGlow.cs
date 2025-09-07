using UnityEngine;

public class LavaGlow : MonoBehaviour
{
    private Material lavaMaterial;
    private Color baseColor;
    public float glowSpeed = 2f;
    public float glowIntensity = 0.5f;

    void Start()
    {
        // Automatically get material from this object's renderer
        lavaMaterial = GetComponent<Renderer>().material;
        baseColor = lavaMaterial.GetColor("_EmissionColor");
    }

    void Update()
    {
        float emission = (Mathf.Sin(Time.time * glowSpeed) + 1f) * 0.5f * glowIntensity;
        Color finalColor = baseColor * Mathf.LinearToGammaSpace(emission + 1f);
        lavaMaterial.SetColor("_EmissionColor", finalColor);
    }
}
