using System;
using System.Collections;
using _Project.Scripts.CameraScripts;
using _Project.Scripts.CarScripts;
using _Project.Scripts.CheckpointsScripts;
using _Project.Scripts.InteractScripts.CarInteractScripts;
using _Project.Scripts.OdinSerializerSavesAndLoads;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace _Project.Scripts.PlayerScripts
{
    public class DrivingPlayer : MonoCache
    {
        public const string HoldKeyF = "hold_key_f";
        public const string RigBuilderListCountKey = "rig_builder_list_count";

        [SerializeField] OdinSerializerControllerSaveAndLoad odinSerializerControllerSaveAndLoad;

        [SerializeField] Transform pointForExit;

        [Header("Camera")]
        [SerializeField] Camera mainCamera;

        [Header("Character Controller")]
        //[SerializeField] Rigidbody rb;
        [SerializeField] CharacterController characterController;

        [Header("Cinemachine")]
        [SerializeField] GameObject cinemachineCamera;

        [Header("Colliders")]
        [SerializeField] BoxCollider carCollider;

        [Header("Animator")]
        [SerializeField] Animator playerAnimator;
        [SerializeField] Animator carDoorAnimator;

        [Header("Player Transform")]
        [SerializeField] Transform playerTransform;

        [Header("Image Interact 'Hold'")]
        public Image imageInteractHold;

        [Header("RigBuilder <<IK>> ")]
        [SerializeField] RigBuilder rigBuilder;

        //int RigDoorHandleTriggerForExitingCar = 5;
        //int RigDoorHandleTriggerForEnteringCar = 6;

        [Header("Collider Left Door Car")]
        [SerializeField] SphereCollider sphereColliderLeftDoor;

        [HideInInspector]
        public bool isInCar = false;
        [HideInInspector]
        public int isHoldKeyF = 0; // false
        [HideInInspector]
        public int rigBuilderCount = 0;

        [HideInInspector]
        public int rigHeadIndex = 0;

        [Header("References From Other Classes")]
        [SerializeField] InteractionDoorCar interactionDoorCar;
        [SerializeField] CameraController cameraController;
        [SerializeField] CheckpointManager checkpointManager;
        [SerializeField] TeleportCar teleportCar;
        [SerializeField] CarAnimation carAnimation;

        [Header("Parent Object")]
        public Transform parentObject;

        [Header("Child Object")]
        [SerializeField] Transform player;


        [Header("Main Window Missions")]
        [SerializeField] GameObject panelMissions;

        [Header("Settings")]
        [SerializeField] float speedExitingFromCar = .2f;

        Vector3 newRotationPlayer = new Vector3(0f, 0f, 0f);

        Quaternion rotationZero = new Quaternion(0f, 0f, 0f, 0f);

        bool isMovePlayerForEventAnimation = false;
        bool isStopPlayerForEventAnimation = false;

        [HideInInspector] // number empty object "--DINAMIC_OBJECTS--" (parent) in hierarchy for player (child)
        public bool isParentDinamicObjects = false;

        private void Start()
        {
            imageInteractHold.gameObject.SetActive(false);
        }

        public override void OnTick()
        {
            if (carAnimation.isParkingEndSecondLocation && !isParentDinamicObjects)
            {
                player.SetParent(parentObject);
                isParentDinamicObjects = true;
            }

            if (isMovePlayerForEventAnimation
                && !isStopPlayerForEventAnimation)
            {
                // проблема во второй локации в том что игрок начинает движение по глобальным координатам,
                // А должен по локальным!!!

                //rb.Move(Vector3.right * .2f * Time.deltaTime, Quaternion.identity);
                //characterController.Move(Vector3.right * .2f * Time.deltaTime);

                transform.Translate(transform.right * speedExitingFromCar * Time.deltaTime, Space.Self);

                //characterController.Move(new Vector3(pointForExit.localPosition.x, 0f, 0f) * .5f * Time.deltaTime);

            }

            if (Keyboard.current.fKey.isPressed && imageInteractHold.fillAmount < 1 && imageInteractHold.gameObject.activeSelf
            && isHoldKeyF == 0)
            {
                imageInteractHold.fillAmount += 0.4f * Time.deltaTime;

                imageInteractHold.transform.DOScale(new Vector3(0.8f, 0.8f, 0.8f), 6f);


                if (imageInteractHold.fillAmount == 1)
                {
                    imageInteractHold.gameObject.SetActive(false);

                    ExitingCar();

                    isHoldKeyF = 1; // hold key end

                }

            }

            else if (imageInteractHold.fillAmount < 1 && imageInteractHold.gameObject.activeSelf)
            {
                imageInteractHold.fillAmount -= 0.2f * Time.deltaTime;

                imageInteractHold.transform.DOScale(new Vector3(1f, 1f, 1f), 6f);
            }
        }

        private void ExitingCar()
        {
            carCollider.isTrigger = true;

            mainCamera.transform.localRotation = rotationZero;

            cinemachineCamera.SetActive(false);

            for (int i = 0; i < rigBuilder.layers.Count; i++)
            {
                rigBuilder.layers[i].active = false;
            }



            // RigBuilder IK

            // временно отключил IK
            //rigBuilder.layers[RigDoorHandleTriggerForExitingCar].active = true;
            //rigBuilder.layers[RigDoorHandleTriggerForEnteringCar].active = false;

            //--------------

            cameraController.ResetCameraRotation();

            carDoorAnimator.SetBool("isOpenAndCloseDoor", true);

            playerAnimator.SetTrigger("isExitingCar");

            //interactionDoorCar.isParentCar = true;
            //isParentDinamicObjects = true; // set true (for odin serializer) choise him how parent object

            //Debug.Log("isParentDinamicObjects: " + isParentDinamicObjects);

            EndPlayAnimationExitingCarCoroutine().Forget();
        }

        private async UniTaskVoid EndPlayAnimationExitingCarCoroutine()
        {
            try 
            { 
                await UniTask.Delay(7000, cancellationToken: this.GetCancellationTokenOnDestroy());

                this.transform.localEulerAngles = newRotationPlayer; // for right rotate player after the end animation "exit from car"

                playerAnimator.SetTrigger("isIdle");

                imageInteractHold.fillAmount = 0;

                carDoorAnimator.SetBool("isOpenAndCloseDoor", false);

                rigBuilder.layers[rigHeadIndex].active = true;

                //await UniTask.Delay(1000, cancellationToken: this.GetCancellationTokenOnDestroy());
                carCollider.isTrigger = false;

                isInCar = false;

                if (!teleportCar.isSecondLocation)
                {
                    checkpointManager.checkpointsArray[0].SetActive(true); // exit from car in first location
                    checkpointManager.checkpointsArray[1].SetActive(true); // enter in shop
                }

                else
                    checkpointManager.checkpointsArray[3].SetActive(true); // exit from car in second location

                cinemachineCamera.SetActive(true);

                panelMissions.SetActive(true);

            }
            catch (Exception ex) { Debug.LogError(ex); }
        }

        [ContextMenu("Reset Key Driver (Польз.)")]
        public void DeleteKeys()
        {
            PlayerPrefs.DeleteKey(HoldKeyF);
            PlayerPrefs.DeleteKey(RigBuilderListCountKey);

            Debug.Log("Удаление ключей Водителя");
        }

        public void MovePlayerEvent()
        {
            isMovePlayerForEventAnimation = true;

            isStopPlayerForEventAnimation = false;
        }

        public void StopPlayerEvent()
        {
            isMovePlayerForEventAnimation = false;

            isStopPlayerForEventAnimation = true;
        }
    }
}