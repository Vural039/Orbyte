using UnityEngine;
using UnityEngine.EventSystems;

public class PlanetButton : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public GameObject prefab;
    public int count = 3; // maksimum spawn sayısı

    private GameObject currentObject;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (count <= 0)
            return;

        currentObject = Instantiate(prefab);
        count--;

        MoveObject(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (currentObject != null)
        {
            MoveObject(eventData);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        currentObject = null;
    }

    void MoveObject(PointerEventData eventData)
    {
        Vector3 screenPos = eventData.position;
        screenPos.z = 10f;

        Vector3 worldPos = Camera.main.ScreenToWorldPoint(screenPos);
        currentObject.transform.position = worldPos;
    }
}
