using UnityEngine;
public class NexusArenaBootstrap : MonoBehaviour
{
    void Start()
    {
        RenderSettings.ambientLight = new Color(.65f, .68f, .72f);
        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "Arena";
        floor.transform.localScale = new Vector3(8,1,8);
        var mat = new Material(Shader.Find("Standard")); mat.color = new Color(.22f,.32f,.25f);
        floor.GetComponent<Renderer>().material = mat;

        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Jugador";
        player.transform.position = new Vector3(0,1,0);
        Destroy(player.GetComponent<Collider>());
        var cc = player.AddComponent<CharacterController>();
        cc.height = 2; cc.radius = .45f;
        player.AddComponent<NexusPlayerController>();

        GameObject cam = new GameObject("Main Camera");
        cam.tag = "MainCamera";
        var camera = cam.AddComponent<Camera>();
        cam.AddComponent<AudioListener>();
        var follow = cam.AddComponent<NexusCameraFollow>();
        follow.target = player.transform;
        player.GetComponent<NexusPlayerController>().cameraTransform = cam.transform;

        GameObject zone = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        zone.name = "Zona segura (visual)";
        zone.transform.position = new Vector3(0,.05f,0);
        var zmat = new Material(Shader.Find("Standard"));
        zmat.color = new Color(.1f,.7f,1f,.25f);
        zone.GetComponent<Renderer>().material = zmat;
        var safe = zone.AddComponent<NexusSafeZone>();
        safe.visual = zone.transform;
        Destroy(zone.GetComponent<Collider>());

        GameObject hud = new GameObject("HUD");
        hud.AddComponent<NexusHUD>().zone = safe;
    }
}
