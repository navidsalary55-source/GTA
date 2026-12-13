using UnityEngine;

public class CameraRig : MonoBehaviour
{
    public Transform target; public float sensitivity=3f;
    float yaw,pitch=12f; bool firstPerson;
    void LateUpdate()
    {
        if(target==null) return;
        if(Input.GetKeyDown(KeyCode.V)) firstPerson=!firstPerson;
        if(Input.GetMouseButton(1)){yaw+=Input.GetAxis("Mouse X")*sensitivity; pitch-=Input.GetAxis("Mouse Y")*sensitivity;}
        pitch=Mathf.Clamp(pitch,-15,65);
        Vector3 focus=target.position+Vector3.up*(firstPerson?1.55f:1.3f);
        Quaternion rot=Quaternion.Euler(pitch,yaw,0);
        transform.position=firstPerson?focus:focus+rot*new Vector3(0,1.2f,-5.5f);
        transform.rotation=rot;
        if(!firstPerson) transform.LookAt(focus);
    }
}
