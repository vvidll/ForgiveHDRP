using UnityEngine;
using UnityEngine.InputSystem;

namespace _Project.Scripts.FlashlightScripts 
{
    // скрипт отвечающий за управление фонариком
    public class FlashlightController : MonoCache
    {
        [SerializeField] Light _spotLight;

        int _isKeyPressONOrOFF = 0;

        public override void OnTick()
        {
            OnAndOffLight();
        }

        public void OnAndOffLight()
        {
            if (Keyboard.current.eKey.wasPressedThisFrame) 
            {
                switch (_isKeyPressONOrOFF) 
                {
                    case 0:
                        _isKeyPressONOrOFF = 1;
                        OnFlashlight();
                        break;

                    case 1:
                        _isKeyPressONOrOFF = 0;
                        OffFlashlight();
                        break;
                }
            }
        }

        public void OnFlashlight() => _spotLight.gameObject.SetActive(true);

        public void OffFlashlight() => _spotLight.gameObject.SetActive(false);
    }
}

