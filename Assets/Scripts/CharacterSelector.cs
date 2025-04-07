using UnityEngine;
using UnityEngine.UI;

public class CharacterSelector : MonoBehaviour
{
    public GameObject knightCharacter;
    public GameObject humanMaleCharacter;
    
    public Button knightSlot;
    public Button humanMaleSlot;

    public Camera knightCamera; // Reference to knight's camera
    private CameraFollow cameraFollowScript; // Reference to the camera follow script

    void Start()
    {
        // Get the camera follow script reference
        cameraFollowScript = knightCamera.GetComponent<CameraFollow>();
        
        // Activate both characters initially
        knightCharacter.SetActive(true);
        humanMaleCharacter.SetActive(true);

        // Initial camera setup
        if (cameraFollowScript != null)
        {
            cameraFollowScript.player = knightCharacter.transform;
        }

        // Add click listeners to character slots
        knightSlot.onClick.AddListener(() => SelectCharacter(0));
        humanMaleSlot.onClick.AddListener(() => SelectCharacter(1));
    }

    void SelectCharacter(int index)
    {
        // Deactivate both characters
        knightCharacter.SetActive(false);
        humanMaleCharacter.SetActive(false);

        // Activate selected character and update camera target
        if (index == 0)
        {
            knightCharacter.SetActive(true);
            if (cameraFollowScript != null)
            {
                cameraFollowScript.player = knightCharacter.transform;
            }
        }
        else if (index == 1)
        {
            humanMaleCharacter.SetActive(true);
            if (cameraFollowScript != null)
            {
                cameraFollowScript.player = humanMaleCharacter.transform;
            }
        }
    }
}