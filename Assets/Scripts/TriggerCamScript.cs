using UnityEditor;
using UnityEngine;

public class TriggerCamScript : MonoBehaviour
{
    [SerializeField] Vector3 pos;
    void OnTriggerEnter2D(Collider2D collision)
    {
        
        Debug.Log("trigger");
        Camera.main.GetComponent<CamScript>().ToPos(pos);
    }
}
