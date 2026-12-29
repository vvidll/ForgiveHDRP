using System;
using System.IO;
using _Project.Scripts.CarScripts;
using _Project.Scripts.InteractScripts;
using _Project.Scripts.InteractScripts.CarInteractScripts;
using _Project.Scripts.InteractScripts.ItemInteractionForCarRepairScripts;
using _Project.Scripts.InteractScripts.ItemsInteractionForSurvivalScripts;
using _Project.Scripts.InventoryScripts;
using _Project.Scripts.MissionsScripts;
using _Project.Scripts.PlayerScripts;
using _Project.Scripts.ProjectSettingsScripts;
using OdinSerializer;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.SceneManagement;


namespace _Project.Scripts.OdinSerializerSavesAndLoads
{
    public class OdinSerializerControllerSaveAndLoad : MonoBehaviour
    {
        readonly string filePath = "C:/Users/Impossible/AppData/LocalLow/Noise Wind/NewForgive/_Autosave.log";

        [Header("Position and Rotation Car")]
        [SerializeField] Transform carTransform;

        [Header("Settings Initial Animation")]
        [SerializeField] SettingsAnimationCarAndPlayerPositionStartGame settingsInitialAnimation;

        [Header("RigBuilder")]
        [SerializeField] RigBuilder rigBuilder;

        [Header("References From Other Classes")]
        [SerializeField] DrivingPlayer drivingPlayer;
        [SerializeField] CarAnimation carAnimation;
        [SerializeField] InteractionDoorCar interactionDoorCar;
        [SerializeField] DialogueEditorManager dialogueWithSaler;
        [SerializeField] TeleportCar teleportCar;
        [SerializeField] CheckCompleteTasksNotepad checkCompleteTasksNotepad;
        [SerializeField] CommonInteractionItems[] commonEnabledInteractionItems; // array enabled items

        [SerializeField] ItemShopInteraction[] itemShopInteraction;
        [SerializeField] ItemRepairCarInteract[] itemRepairCarInteract;

        [SerializeField] ShowMissionsManager showMissionsManager;
        [SerializeField] SellerInteract sellerInteract;

        [Header("Missions")]
        [SerializeField] GameObject[] missions;
        [SerializeField] GameObject windowMissions;

        private void Awake()
        {
            if (File.Exists(filePath) && SceneManager.GetActiveScene().name == "GameScene") 
                LoadData();
        }

        public void SaveData(SaveDataPlayer saveDataPlayer)
        {
            try
            {
                using (FileStream fileStream = new FileStream(filePath, FileMode.Create))
                {
                    CommonSaveData(saveDataPlayer);

                    byte[] bytes = SerializationUtility.SerializeValue(saveDataPlayer, DataFormat.JSON);

                    fileStream.Write(bytes);
                }
            }

            catch (IOException ex)
            {
                Debug.LogError(ex.Message);
            }

            catch (Exception ex)
            {
                Debug.LogError(ex.Message);
            }
        }

        private void LoadData()
        {
            try
            {
                using (FileStream fileStream = new FileStream(filePath, FileMode.Open))
                {
                    byte[] bytes = new byte[fileStream.Length]; // создаем массив размерностью - размера файла
                    fileStream.Read(bytes, 0, bytes.Length); // читаем все до последнего байта

                    SaveDataPlayer saveDataPlayer = SerializationUtility.DeserializeValue<SaveDataPlayer>(bytes, DataFormat.JSON);

                    CommonLoadData(saveDataPlayer);
                }
            }

            catch (IOException ex)
            {
                Debug.LogError(ex.Message);
            }

            catch (Exception ex)
            {
                Debug.LogError(ex.Message);
            }

        }

        private void CommonLoadData(SaveDataPlayer saveDataPlayer)
        {
            settingsInitialAnimation.isFirstLaunchGame = saveDataPlayer.isFirtsLaunchGame;
            drivingPlayer.isInCar = saveDataPlayer.isInCar;
            settingsInitialAnimation.isEnoughPlayInitialAnimation = saveDataPlayer.isEnoughPlayInitialAnimation;

            drivingPlayer.isParentDinamicObjects = saveDataPlayer.isParentDinamicObjects;

            this.transform.localPosition = saveDataPlayer.playerPosition;
            this.transform.localRotation = saveDataPlayer.playerRotation;

            CounterAddItemsController.countAddSurvivalItems = saveDataPlayer.countAddSurvivalItems;
            CounterAddItemsController.countAddRepairCarItems = saveDataPlayer.countAddRepairCarItems;

            dialogueWithSaler.hasBoughtItemsInShop = saveDataPlayer.hasBoughtItemsInShop;

            checkCompleteTasksNotepad.completeMissionItemsForSurvival = saveDataPlayer.completeMissionItemsForSurvival;

            if (dialogueWithSaler.hasBoughtItemsInShop && checkCompleteTasksNotepad.completeMissionItemsForSurvival)
            {
                foreach (CommonInteractionItems interactionItems in commonEnabledInteractionItems)
                    interactionItems.gameObject.SetActive(false);
            }

            sellerInteract.dialogueCountStart = saveDataPlayer.dialogueNumberCount;

            LoadLocation(saveDataPlayer);

            settingsInitialAnimation.isParking = saveDataPlayer.isSettingsParking;

            if (settingsInitialAnimation.isParking)
            {
                settingsInitialAnimation.positionCarAfterParking = saveDataPlayer.carPosition;
                settingsInitialAnimation.rotationCarAfterParking = saveDataPlayer.carRotation;
            }

            carAnimation.isParkingEndFirstLocation = saveDataPlayer.isParkingEndFirstLocation;
            carAnimation.isParkingEndSecondLocation = saveDataPlayer.isParkingEndSecondLocation;

            if (!teleportCar.isSecondLocation) carAnimation.carAnimator.SetBool("isParkingEndFirstLocation", true);

            else
                carAnimation.carAnimator.SetBool("isParkingEndSecondLocation", true);

            carTransform.position = saveDataPlayer.carPosition;
            carTransform.rotation = saveDataPlayer.carRotation;

            for (int i = 1; i < rigBuilder.layers.Count; i++)
            {
                rigBuilder.layers[i].active = saveDataPlayer.isLayersRigBuilderPlayer;
            }

            LoadMission(saveDataPlayer);

            foreach(var itemsSurvival in itemShopInteraction)
                itemsSurvival.toggleInNotepadForItemMission.isOn = saveDataPlayer.isOnItemsForSurvival;

            foreach(var itemsRepair in itemRepairCarInteract)
                itemsRepair.toggleInNotepadItemRepairCarMission.isOn = saveDataPlayer.isOnItemsForCarRepair;

        }

        private void CommonSaveData(SaveDataPlayer saveDataPlayer) 
        {
            settingsInitialAnimation.OffInitialAnimation();

            saveDataPlayer.playerPosition = this.transform.localPosition;
            saveDataPlayer.playerRotation = this.transform.localRotation;

            // save count items and boughts items for missions
            saveDataPlayer.countAddSurvivalItems = CounterAddItemsController.countAddSurvivalItems;
            saveDataPlayer.countAddRepairCarItems = CounterAddItemsController.countAddRepairCarItems;

            saveDataPlayer.hasBoughtItemsInShop = dialogueWithSaler.hasBoughtItemsInShop;

            saveDataPlayer.completeMissionItemsForSurvival = checkCompleteTasksNotepad.completeMissionItemsForSurvival;

            // save dialogue id
            saveDataPlayer.dialogueNumberCount = sellerInteract.dialogueCountStart;

            // save location current
            saveDataPlayer.isSecondLocation = teleportCar.isSecondLocation;

            saveDataPlayer.isSettingsParking = settingsInitialAnimation.isParking;

            if (settingsInitialAnimation.isParking == true)
            {
                saveDataPlayer.carPosition = settingsInitialAnimation.positionCarAfterParking;
                saveDataPlayer.carRotation = settingsInitialAnimation.rotationCarAfterParking;
            }

            saveDataPlayer.isParkingEndFirstLocation = carAnimation.isParkingEndFirstLocation;
            saveDataPlayer.isParkingEndSecondLocation = carAnimation.isParkingEndSecondLocation;

            saveDataPlayer.carPosition = carTransform.position;
            saveDataPlayer.carRotation = carTransform.rotation;

            // need save current animation clip for car
            saveDataPlayer.isFirtsLaunchGame = settingsInitialAnimation.isFirstLaunchGame;
            saveDataPlayer.isInCar = drivingPlayer.isInCar;
            saveDataPlayer.isEnoughPlayInitialAnimation = settingsInitialAnimation.isEnoughPlayInitialAnimation;

            saveDataPlayer.isParentDinamicObjects = drivingPlayer.isParentDinamicObjects;

            // need save current animation clip for player
            for (int i = 1; i < rigBuilder.layers.Count; i++)
            {
                saveDataPlayer.isLayersRigBuilderPlayer = rigBuilder.layers[i].active;
            }

            SaveMission(saveDataPlayer);

            foreach (var itemsSurvival in itemShopInteraction)
                saveDataPlayer.isOnItemsForSurvival = itemsSurvival.toggleInNotepadForItemMission.isOn;

            foreach (var itemsRepair in itemRepairCarInteract)
                saveDataPlayer.isOnItemsForCarRepair = itemsRepair.toggleInNotepadItemRepairCarMission.isOn;

        }

        private void LoadLocation(SaveDataPlayer saveDataPlayer) 
        {
            teleportCar.isSecondLocation = saveDataPlayer.isSecondLocation;

            if (teleportCar.isSecondLocation)
            {
                teleportCar.firstLocation.SetActive(false);
                teleportCar.secondLocation.SetActive(true);
            }

            else
            {
                teleportCar.firstLocation.SetActive(true);
                teleportCar.secondLocation.SetActive(false);
            }
        }

        private void SaveMission(SaveDataPlayer saveDataPlayer)
        {
            saveDataPlayer.indexCurrentMission = showMissionsManager.indexCurrentMission;

            saveDataPlayer.isFindSuitableLocation = showMissionsManager.isFindSuitableLocation;
            saveDataPlayer.isNeedCarCheck = showMissionsManager.isNeedCarCheck;
            saveDataPlayer.isFindItemsForCarRepair = showMissionsManager.isFindItemsForCarRepair;
        }
        private void LoadMission(SaveDataPlayer saveDataPlayer) 
        {
            windowMissions.SetActive(true);
            showMissionsManager.indexCurrentMission = saveDataPlayer.indexCurrentMission;

            showMissionsManager.isFindSuitableLocation = saveDataPlayer.isFindSuitableLocation;
            showMissionsManager.isNeedCarCheck = saveDataPlayer.isNeedCarCheck;
            showMissionsManager.isFindItemsForCarRepair = saveDataPlayer.isFindItemsForCarRepair;

            missions[showMissionsManager.indexCurrentMission].SetActive(true);

            if(showMissionsManager.isFindSuitableLocation)
                showMissionsManager.markerSuitableLocationOnCompass.SetActive(true);
            else
                showMissionsManager.markerSuitableLocationOnCompass.SetActive(false);

            if (showMissionsManager.isNeedCarCheck)
                showMissionsManager.markerCarOnCompass.SetActive(true);
            else
                showMissionsManager.markerCarOnCompass.SetActive(false);

            if (showMissionsManager.isFindItemsForCarRepair)
            {
                foreach (var items in showMissionsManager.markersItemsForRepairCar)
                    items.SetActive(true);

                showMissionsManager.itemsForSurvivalInNight.SetActive(false);
                showMissionsManager.itemsForCarRepair.SetActive(true);
            }

            else 
            {
                foreach (var items in showMissionsManager.markersItemsForRepairCar)
                    items.SetActive(false);

                showMissionsManager.itemsForSurvivalInNight.SetActive(true);
                showMissionsManager.itemsForCarRepair.SetActive(false);
            }
        }
    }

}

[Serializable]
public class SaveDataPlayer
{
    public string childId;
    public string parentId;

    [Header("Position and Rotation Player")]
    public Vector3 playerPosition;
    public Quaternion playerRotation;

    [Header("Position and Rotation Car")]
    public Vector3 carPosition;
    public Quaternion carRotation;

    public bool isFirtsLaunchGame;
    public bool isSettingsParking;
    public bool isParkingEndFirstLocation, isParkingEndSecondLocation;


    public bool isLayersRigBuilderPlayer;

    public bool isEnoughPlayInitialAnimation;

    public bool isInCar;
    public bool isParentDinamicObjects;

    // Location
    public bool isSecondLocation;

    // Missions int
    public bool completeMissionItemsForSurvival;

    public int countAddSurvivalItems;
    public int countAddRepairCarItems;

    public int indexCurrentMission;

    // Missions bool
    public bool isNeedCarCheck = false;
    public bool isFindSuitableLocation = false;
    public bool isFindItemsForCarRepair = false;

    // Notepad Toggles
    public bool isOnItemsForSurvival;
    public bool isOnItemsForCarRepair;

    // Dialogue
    public int dialogueNumberCount;

    public bool hasBoughtItemsInShop;
}