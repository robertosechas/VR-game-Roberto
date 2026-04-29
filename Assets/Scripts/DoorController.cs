using UnityEngine;

public class DoorController : MonoBehaviour
{
    [SerializeField] private Transform door;
    [SerializeField] private Vector3 openOffset = new Vector3(0f, 2f, 0f);
    [SerializeField] private float speed = 2f;

    private Vector3 closedPos;
    private Vector3 openPos;
    private bool opening;

    private void Start()
    {
        if (door == null) door = transform;
        closedPos = door.position;
        openPos = closedPos + openOffset;
    }

    public void OpenDoor()
    {
        opening = true;
    }

    private void Update()
    {
        if (!opening) return;
        door.position = Vector3.Lerp(door.position, openPos, Time.deltaTime * speed);
    }
}