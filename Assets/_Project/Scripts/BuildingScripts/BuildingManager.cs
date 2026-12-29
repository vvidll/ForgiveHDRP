using _Project.Scripts.MissionsScripts;
using UnityEngine;
using UnityEngine.InputSystem;

// скрипт отвечающий за общую работу постройки объектов
public class BuildingManager : MonoBehaviour
{
    //[SerializeField] BuildingPlaceCollision[] buildingPointsCollisions;
    [SerializeField] BuildingPlaceCollision buildingPlaceCollisions;

    [SerializeField] Transform parentObjectTerrain;
    [SerializeField] Transform currentObject;

    [SerializeField] GameObject buildingPlace;
    //[SerializeField] GameObject[] buildingPoints;

    public bool isHasPlacedItem = false;

    [SerializeField] public string nameItemForBuilding;

    private void Update()
    {
        ChangePositionModelY();
        ChangeRotateModelY();
        ChangePositionModelZ();

        if (buildingPlaceCollisions.isGroundedForPlaceBuildings && Mouse.current.leftButton.wasPressedThisFrame)
        {
            currentObject.SetParent(parentObjectTerrain);
            buildingPlace.SetActive(false);
            this.enabled = false;

            isHasPlacedItem = true;
        }
    }

    public void ChangePositionModelY()
    {
        if (Keyboard.current.yKey.isPressed && transform.localPosition.y <= 1f)
            transform.localPosition += new Vector3(0, .01f, 0);

        if (Keyboard.current.hKey.isPressed && transform.localPosition.y >= -.5f)
            transform.localPosition += new Vector3(0, -.01f, 0);
    }

    public void ChangeRotateModelY()
    {
        if(Keyboard.current.zKey.isPressed)
            transform.RotateAround(transform.position, Vector3.up, 1f);

        if(Keyboard.current.xKey.isPressed)
            transform.RotateAround(transform.position, -Vector3.up, 1f);

    }

    public void ChangePositionModelZ() 
    {
        if(Keyboard.current.jKey.isPressed)
            transform.localPosition += new Vector3(0, 0, .05f);

        if (Keyboard.current.mKey.isPressed)
            transform.localPosition += new Vector3(0, 0, -.05f);
    }
}
