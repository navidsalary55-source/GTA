using UnityEngine;

public class MissionMarker : MonoBehaviour
{
    bool complete;
    void Update()
    {
        transform.Rotate(0,45*Time.deltaTime,0);
        if(!complete && GameObject.FindWithTag("Player") is GameObject p &&
           Vector3.Distance(p.transform.position,transform.position)<2.5f)
        {
            complete=true; Debug.Log("Mission complete! First task finished.");
            GetComponent<Renderer>().material.color=Color.green;
        }
    }
}
