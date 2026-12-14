using _Project.Scripts.CheckpointsScripts;
using _Project.Scripts.InventoryScripts;
using UnityEngine;

public class DialogueEditorManager : MonoBehaviour
{
    [Header("REFERENCES")]
    [SerializeField] CheckCompleteTasksNotepad checkCompleteTasksNotepad;
    [SerializeField] CheckpointManager checkpointManager;





    [HideInInspector]
    public bool hasBoughtItemsInShop = false;

    public void SelectOptionForPurchaseItems()
    {
        if (checkCompleteTasksNotepad.completeMissionItemsForSurvival == false)
        {
            Debug.LogError("You didnt take the items!");
        }

        else
        {
            hasBoughtItemsInShop = true;
            checkpointManager.checkpointsArray[2].SetActive(true); // sit in the car
        }

    }

    public void WaitForPlayerBuy() 
    {

    }
}
