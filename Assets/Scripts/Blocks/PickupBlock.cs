using UnityEngine;

public class PickupBlock : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
            other.GetComponent<BlockStack>().AddBlock(transform);
    }
}