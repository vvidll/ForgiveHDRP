using _Project.Scripts.PlayerScripts;
using UnityEngine;

namespace _Project.Scripts.CarScripts
{

    // скрипт отвечающий за появление иконки зажатия для выхода из машины
    public class CarAnimation : MonoBehaviour
    {
        [SerializeField] DrivingPlayer drivingPlayer;

        [SerializeField] public Animator carAnimator;

        [SerializeField] TeleportCar teleportCar;

        [HideInInspector]
        public bool isParkingEndFirstLocation = false, isParkingEndSecondLocation = false;

        public void ExitFromCar()
        {
            if (!teleportCar.isSecondLocation)
            {
                isParkingEndFirstLocation = true;
                carAnimator.SetBool("isParkingEndFirstLocation", isParkingEndFirstLocation);
            }

            else 
            {
                isParkingEndSecondLocation = true;
                carAnimator.SetBool("isParkingEndSecondLocation", isParkingEndSecondLocation);
            }



            //Debug.Log("image active!");
            drivingPlayer.imageInteractHold.gameObject.SetActive(true);
        }

    }
}