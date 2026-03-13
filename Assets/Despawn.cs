using UnityEngine;

public class Despawn : MonoBehaviour
{
    void OnTriggerExit(Collider other){

        Destroy(other.gameObject);
    }
}
