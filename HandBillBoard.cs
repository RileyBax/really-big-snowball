using UnityEngine;

public class HandBillBoard : MonoBehaviour
{

    void LateUpdate()
    {
        
        transform.LookAt(PlayerController.Instance.transform.position);

        

    }
}
