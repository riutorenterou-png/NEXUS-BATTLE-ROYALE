using UnityEngine;
public class NexusHUD : MonoBehaviour
{
    public NexusSafeZone zone;
    void OnGUI()
    {
        GUI.Box(new Rect(15, 15, 240, 70), "NEXUS BATTLE ROYALE");
        GUI.Label(new Rect(28, 42, 220, 25), "Prototipo local • Explora la arena");
        GUI.Label(new Rect(15, 92, 300, 25), "WASD: mover | Shift: correr | Espacio: saltar");
    }
}
