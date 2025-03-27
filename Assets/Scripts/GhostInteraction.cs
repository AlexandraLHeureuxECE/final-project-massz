using UnityEngine;

public class GhostInteraction : MonoBehaviour
{
    private bool hasTalked = false;

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.CompareTag("Ghost") && !hasTalked)
        {
            Debug.Log("Player talked to the ghost!");
            ProgressionManager.instance.AddCoins(1);
            hasTalked = true;
        }
    }
}