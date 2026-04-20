using UnityEngine;

public class ButtonSimple : MonoBehaviour
{
    public int floor;
    public ElevatorSimple elevator;

    void OnMouseDown()
    {
        Press();
    }

    public void Press()
    {
        Debug.Log("Pressed floor: " + floor);
        elevator.RequestFloor(floor);
    }
}