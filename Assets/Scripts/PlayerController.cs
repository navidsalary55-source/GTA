using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    CharacterController cc; float vertical; public float walkSpeed=5f, runSpeed=8f;
    public bool InVehicle {get; private set;}
    VehicleController vehicle;
    void Start(){ cc=GetComponent<CharacterController>(); }
    void Update()
    {
        if(InVehicle)
        {
            if(Input.GetKeyDown(KeyCode.E)){ vehicle.Exit(this); }
            return;
        }
        float h=Input.GetAxisRaw("Horizontal"), v=Input.GetAxisRaw("Vertical");
        Vector3 move=transform.right*h+transform.forward*v;
        if(move.sqrMagnitude>1) move.Normalize();
        float speed=Input.GetKey(KeyCode.LeftShift)?runSpeed:walkSpeed;
        if(cc.isGrounded && vertical<0) vertical=-1f;
        vertical += Physics.gravity.y*Time.deltaTime;
        cc.Move((move*speed+Vector3.up*vertical)*Time.deltaTime);
        if(Input.GetKeyDown(KeyCode.E))
        {
            var cars=FindObjectsOfType<VehicleController>();
            foreach(var c in cars) if(Vector3.Distance(transform.position,c.transform.position)<3f){ c.Enter(this); break; }
        }
    }
    public void SetVehicle(VehicleController v){vehicle=v;InVehicle=true;cc.enabled=false;gameObject.SetActive(false);}
    public void LeaveVehicle(Vector3 p){gameObject.SetActive(true);transform.position=p;cc.enabled=true;InVehicle=false;vehicle=null;}
}
