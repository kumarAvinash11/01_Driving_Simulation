using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject vehicle;

    public float cameraXposition = 0.0f;
    public float cameraYposition = 5.0f;
    public float cameraZposition = -7.0f;

    void Start()
    {
        
    }

    // Update is called once per frame
    void LateUpdate()   
    {
        transform.position = vehicle.transform.position  + new Vector3(cameraXposition, cameraYposition, cameraZposition);
    }
}
