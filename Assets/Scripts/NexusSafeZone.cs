using UnityEngine;
public class NexusSafeZone : MonoBehaviour
{
    public Transform visual;
    public float startRadius = 35f, endRadius = 5f, shrinkDuration = 240f;
    float elapsed;
    void Update()
    {
        elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(elapsed / shrinkDuration);
        float radius = Mathf.Lerp(startRadius, endRadius, t);
        if (visual) visual.localScale = new Vector3(radius * 2, 0.15f, radius * 2);
    }
}
