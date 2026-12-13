using UnityEngine;

public class VehicleController : MonoBehaviour
{
    PlayerController driver; public float speed=12f, turnSpeed=90f;
    void Update()
    {
        if(driver==null) return;
        float v=Input.GetAxis("Vertical"), h=Input.GetAxis("Horizontal");
        transform.Rotate(0,h*turnSpeed*Time.deltaTime*Mathf.Sign(Mathf.Abs(v)<.05f?1:v));
        transform.position += transform.forward*(v*speed*Time.deltaTime);
        if(Input.GetKeyDown(KeyCode.E)) Exit(driver);
    }
    public void Enter(PlayerController p){if(driver!=null)return;driver=p;p.SetVehicle(this);}
    public void Exit(PlayerController p){driver=null;p.LeaveVehicle(transform.position-transform.forward*2f);}
}
