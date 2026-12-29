using _Project.Scripts.CarScripts;
using _Project.Scripts.CheckpointsScripts;
using _Project.Scripts.InventoryScripts;
using _Project.Scripts.PlayerScripts;
using _Project.Scripts.ProjectSettingsScripts;
using DialogueEditor;
using UnityEngine;
using UnityEngine.UI;

namespace _Project.Scripts.MissionsScripts
{
    public class ShowMissionsManager : MonoCache
    {
        [Header("Settings Menu")]
        [SerializeField] ChoiseMissionSettings choiseMissionSettings;

        [Header("References From Other Classes")]
        [SerializeField] DrivingPlayer drivingPlayer;
        [SerializeField] CheckCompleteTasksNotepad checkCompleteTasksNotepad;
        [SerializeField] DialogueEditorManager dialogueWithSaler;
        [SerializeField] TeleportCar teleportCar;
        [SerializeField] BuildingManager buildingManagerTent;

        [Header("Notepad")]
        [SerializeField] public GameObject itemsForCarRepair;
        [SerializeField] public GameObject itemsForSurvivalInNight;


        // -- Mission For Buy Items For Survival --
        [Header("Window Mission For Buy Items For Survival----------------------------------")]
        [SerializeField] GameObject windowMissionBuyItemsForSurvival;

        // --------------------------------

        // -- Mission Set In The Car --
        [Header("Window Mission Sit In The Car----------------------------------")]
        [SerializeField] GameObject windowMissionSitInCar;

        [Header("Hint Sit In The Car")]
        [SerializeField] Image imageHintMissionSitInCar;

        // --------------------------------

        // -- Mission Find Suitable Location --
        [Header("Window Mission Find Suitable Location----------------------------------")]
        [SerializeField] GameObject windowMissionFindSuitableLocation;
        [SerializeField] public GameObject markerSuitableLocationOnCompass;

        // --------------------------------

        // -- Mission Set Up a Bonfire --
        [Header("Window Mission Set Up Bonfire----------------------------------")]
        [SerializeField] GameObject windowMissionSetUpBonfire;

        [Header("Button 'Use' Set Up Bonfire ")]
        [SerializeField] Button btnSetUpBonfire;

        // --------------------------------

        // -- Mission Place a Tent --
        [Header("Window Mission Place a Tent----------------------------------")]
        [SerializeField] GameObject windowMissionPlaceTent;

        [Header("Button 'Use' Place a Tent ")]
        [SerializeField] Button btnPlaceTent;

        // --------------------------------

        // -- Mission Prepare Food --
        [Header("Window Mission Prepare Food----------------------------------")]
        [SerializeField] GameObject windowMissionPrepareFood;

        [SerializeField] GameObject cannedFoodItem, canOpenerItem;

        // --------------------------------

        // -- Mission Put a Sleeping Bag --
        [Header("Window Mission Put a Sleeping Bag----------------------------------")]
        [SerializeField] GameObject windowMissionPutSleepingBag;

        [Header("Button 'Use' Put a Sleeping Bag ")]
        [SerializeField] Button btnPutSleepingBag;

        // --------------------------------

        // -- Mission Go Sleep --
        [Header("Window Mission Go Sleep----------------------------------")]
        [SerializeField] GameObject windowMissionGoSleep;

        // --------------------------------

        // -- Mission Check the Car --
        [Header("Window Mission Check the Car----------------------------------")]
        [SerializeField] GameObject windowMissionCheckCar;
        [SerializeField] public GameObject markerCarOnCompass;
        [SerializeField] GameObject triggerCarCheck;

        // --------------------------------

        // -- Mission Find Items For Repair Car --

        [Header("Window Find Items For Repair Car----------------------------------")]
        [SerializeField] GameObject windowMissionFindItemsRepairCar;

        [SerializeField] public GameObject[] markersItemsForRepairCar;

        // --------------------------------

        [HideInInspector]
        public bool isHasPrepareFood = false;
        [HideInInspector]
        public bool isNeedCarCheck = false;
        [HideInInspector]
        public bool isFindSuitableLocation = false;
        [HideInInspector]
        public bool isFindItemsForCarRepair = false;

        [SerializeField] CheckpointManager checkpointManager;

        [Header("Layer Mask Object")]
        [SerializeField] GameObject leftDoorObject;

        [HideInInspector]
        public int indexCurrentMission = 0;


        public override void OnTick()
        {
            if (drivingPlayer.isInCar == false 
                //&& isFindSuitableLocation == false 
                && choiseMissionSettings.isCurrentFirstMissionActive == false
                && checkCompleteTasksNotepad.completeMissionItemsForSurvival == false
                && indexCurrentMission == 0) 
                ShowMissionBuyItemsShopForSurvival();

            /*
            if (checkCompleteTasksNotepad.completeMissionItemsForSurvival == true &&
                dialogueWithSaler.hasBoughtItemsInShop == true && isFindSuitableLocation == false) 
                ShowMissionSitInCar();
            */

            if (buildingManagerTent.isHasPlacedItem == true && isHasPrepareFood == false)
                ShowMissionPrepareFood();
        }

        // должна быть подсказка для открытия блокнота


        public void ShowMissionBuyItemsShopForSurvival() 
        {
            indexCurrentMission = 0;

            windowMissionBuyItemsForSurvival.SetActive(true);

            itemsForCarRepair.SetActive(false);
            itemsForSurvivalInNight.SetActive(true);
        }

        public void ShowMissionSitInCar() 
        {
            indexCurrentMission = 1;

            if (leftDoorObject.layer == LayerMask.NameToLayer("Default"))
                leftDoorObject.layer = LayerMask.NameToLayer("Interaction");

            windowMissionBuyItemsForSurvival.SetActive(false);

            windowMissionSitInCar.SetActive(true);
            imageHintMissionSitInCar.gameObject.SetActive(true);
        }

        public void ShowMissionFindSuitableLocation() 
        {
            indexCurrentMission = 2;

            isFindSuitableLocation = true;

            windowMissionSitInCar.SetActive(false);
            imageHintMissionSitInCar.gameObject.SetActive(false);

            windowMissionFindSuitableLocation.SetActive(true);

            markerSuitableLocationOnCompass.SetActive(true);

        }

        public void ShowMissionSetUpBonfire() 
        {
            indexCurrentMission = 3;

            windowMissionFindSuitableLocation.SetActive(false);
            markerSuitableLocationOnCompass.SetActive(false);

            windowMissionSetUpBonfire.SetActive(true);
            btnSetUpBonfire.gameObject.SetActive(true);
        }

        public void ShowMissionPlaceTent() 
        {
            indexCurrentMission = 4;

            windowMissionSetUpBonfire.SetActive(false);
            btnSetUpBonfire.gameObject.SetActive(false);

            windowMissionPlaceTent.SetActive(true);
            btnPlaceTent.gameObject.SetActive(true);
        }

        public void ShowMissionPrepareFood() 
        {
            indexCurrentMission = 5;

            windowMissionPlaceTent.SetActive(false);
            btnPlaceTent.gameObject.SetActive(false);

            windowMissionPrepareFood.SetActive(true);
            cannedFoodItem.SetActive(true);
            canOpenerItem.SetActive(true);

            isHasPrepareFood = true;
        }

        public void ShowMissionPutSleepingBag() 
        {
            indexCurrentMission = 6;

            windowMissionPrepareFood.SetActive(false);
            cannedFoodItem.SetActive(false);
            canOpenerItem.SetActive(false);

            windowMissionPutSleepingBag.SetActive(true);
            btnPutSleepingBag.gameObject.SetActive(true);
        }

        public void ShowMissionGoSleep() 
        {
            indexCurrentMission = 7;

            windowMissionPutSleepingBag.SetActive(false);
            btnPutSleepingBag.gameObject.SetActive(false);

            windowMissionGoSleep.SetActive(true);
        }

        public void ShowMissionCheckCar() 
        {
            indexCurrentMission = 8;

            windowMissionGoSleep.SetActive(false);

            windowMissionCheckCar.SetActive(true);
            markerCarOnCompass.SetActive(true);

            triggerCarCheck.SetActive(true); 

            isNeedCarCheck = true;
        }

        public void ShowMissionFindItemsForCarRepair() 
        {
            indexCurrentMission = 9;

            windowMissionCheckCar.SetActive(false);
            markerCarOnCompass.SetActive(false);

            triggerCarCheck.SetActive(false);

            isNeedCarCheck = false;

            isFindItemsForCarRepair = true;

            windowMissionFindItemsRepairCar.SetActive(true);

            foreach (GameObject markers in markersItemsForRepairCar)
                markers.SetActive(true);

            itemsForCarRepair.SetActive(true);
            itemsForSurvivalInNight.SetActive(false);
        }
    }
}
