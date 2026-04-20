using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ElevatorSimple : MonoBehaviour
{
    public int currentFloor = 1;
    public float speed = 2f;

    public string state = "Idle";

    private List<int> requests = new List<int>();
    private bool isMoving = false;

    public void RequestFloor(int floor)
    {
        if (floor == currentFloor)
            return;

        if (requests.Contains(floor))
            return;

        requests.Add(floor);

        if (!isMoving)
        {
            StartCoroutine(MoveElevator());
        }
    }

    IEnumerator MoveElevator()
    {
        isMoving = true;

        while (requests.Count > 0)
        {
            int target = GetNextFloor();

            if (target > currentFloor)
                state = "Up";
            else
                state = "Down";

            yield return MoveTo(target);

            requests.Remove(target);
        }

        state = "Idle";
        isMoving = false;
    }

    int GetNextFloor()
    {
        int next = requests[0];

        if (state == "Up")
        {
            int closest = 999;

            for (int i = 0; i < requests.Count; i++)
            {
                int f = requests[i];

                if (f >= currentFloor && f < closest)
                {
                    closest = f;
                    next = f;
                }
            }
        }
        else if (state == "Down")
        {
            int closest = -999;

            for (int i = 0; i < requests.Count; i++)
            {
                int f = requests[i];

                if (f <= currentFloor && f > closest)
                {
                    closest = f;
                    next = f;
                }
            }
        }

        return next;
    }

    IEnumerator MoveTo(int floor)
    {
        float targetY = floor * 3f;

        while (Mathf.Abs(transform.position.y - targetY) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                new Vector3(transform.position.x, targetY, transform.position.z),
                speed * Time.deltaTime
            );

            yield return null;
        }

        currentFloor = floor;
        Debug.Log("Reached Floor: " + currentFloor);
    }
}