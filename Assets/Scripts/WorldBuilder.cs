using UnityEngine;

public class WorldBuilder : MonoBehaviour
{
    Material matRoad, matGrass, matBuilding, matPlayer, matCar, matMission;
    void Start()
    {
        Application.targetFrameRate = 60;
        QualitySettings.vSyncCount = 0;
        matRoad = MakeMat(new Color(.12f,.13f,.15f));
        matGrass = MakeMat(new Color(.18f,.34f,.19f));
        matBuilding = MakeMat(new Color(.42f,.48f,.55f));
        matPlayer = MakeMat(new Color(.12f,.38f,.9f));
        matCar = MakeMat(new Color(.75f,.12f,.08f));
        matMission = MakeMat(new Color(1f,.75f,.05f));
        BuildGround();
        BuildCity();
        BuildPlayer();
        BuildCar(new Vector3(5, .65f, 4));
        BuildMission(new Vector3(-8, .15f, 12));
        var light = new GameObject("Sun").AddComponent<Light>();
        light.type = LightType.Directional; light.intensity = 1.15f;
        light.transform.rotation = Quaternion.Euler(50,-30,0);
        RenderSettings.ambientLight = new Color(.55f,.58f,.62f);
        var cam = new GameObject("Main Camera").AddComponent<Camera>();
        cam.tag = "MainCamera";
        cam.gameObject.AddComponent<AudioListener>();
        var rig = cam.gameObject.AddComponent<CameraRig>();
        rig.target = GameObject.FindWithTag("Player")?.transform;
    }
    Material MakeMat(Color c) { var m = new Material(Shader.Find("Standard")); m.color=c; return m; }
    void Cube(string n, Vector3 p, Vector3 s, Material m)
    {
        var o=GameObject.CreatePrimitive(PrimitiveType.Cube); o.name=n; o.transform.position=p; o.transform.localScale=s; o.GetComponent<Renderer>().material=m;
    }
    void BuildGround()
    {
        Cube("Green district",Vector3.zero,new Vector3(120,.2f,120),matGrass);
        Cube("Main avenue",new Vector3(0,.12f,0),new Vector3(12,.12f,120),matRoad);
        Cube("Cross street",new Vector3(0,.13f,0),new Vector3(120,.12f,10),matRoad);
        for(int i=-5;i<=5;i++)
        {
            Cube("Lane marking",new Vector3(0,.21f,i*10),new Vector3(.18f,.025f,4),matMission);
        }
    }
    void BuildCity()
    {
        for(int x=-4;x<=4;x++) for(int z=-4;z<=4;z++)
        {
            if(Mathf.Abs(x)<=1 || Mathf.Abs(z)<=1) continue;
            float h=Random.Range(5f,18f);
            Cube("Block building",new Vector3(x*12,h/2,z*12),new Vector3(7,h,7),matBuilding);
        }
    }
    void BuildPlayer()
    {
        var p=GameObject.CreatePrimitive(PrimitiveType.Capsule);
        p.name="Player"; p.tag="Player"; p.transform.position=new Vector3(0,1, -5);
        p.GetComponent<Renderer>().material=matPlayer;
        var c=p.AddComponent<CharacterController>(); c.height=2; c.radius=.38f;
        p.AddComponent<PlayerController>();
    }
    void BuildCar(Vector3 pos)
    {
        var car=new GameObject("Compact car"); car.transform.position=pos;
        var body=GameObject.CreatePrimitive(PrimitiveType.Cube); body.transform.SetParent(car.transform,false);
        body.transform.localPosition=new Vector3(0,.45f,0); body.transform.localScale=new Vector3(2, .7f, 3.4f);
        body.GetComponent<Renderer>().material=matCar;
        var roof=GameObject.CreatePrimitive(PrimitiveType.Cube); roof.transform.SetParent(car.transform,false);
        roof.transform.localPosition=new Vector3(0,1.05f,-.2f); roof.transform.localScale=new Vector3(1.55f,.65f,1.7f);
        roof.GetComponent<Renderer>().material=matBuilding;
        car.AddComponent<BoxCollider>().size=new Vector3(2,1.7f,3.4f);
        car.AddComponent<VehicleController>();
    }
    void BuildMission(Vector3 pos)
    {
        var m=GameObject.CreatePrimitive(PrimitiveType.Cylinder); m.name="Mission marker";
        m.transform.position=pos; m.transform.localScale=new Vector3(1.5f,.15f,1.5f);
        m.GetComponent<Renderer>().material=matMission;
        m.AddComponent<MissionMarker>();
    }
}
