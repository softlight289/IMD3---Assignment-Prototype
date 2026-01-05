
using UnityEngine;

public class Collectible : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // --- FIX IS HERE: Turn OFF first, THEN Add Score ---
            
            // 1. Disable the object immediately so it's "gone"
            gameObject.SetActive(false); 
            
            // 2. NOW tell the manager to check the score/start Round 2
            // If Round 2 starts, the Manager will turn this object back ON (SetActive true)
            // and because this script has finished its "Disable" line already, it stays ON.
            GameManager.Instance.AddScore();
        }
    }
}
