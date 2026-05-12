using UnityEngine;

public class HoleTrigger : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<FoxController>() != null)
        {
            if (GameManager.Instance != null) GameManager.Instance.Win();
        }
    }
}
