using UnityEngine;

public class Point : MonoBehaviour
{
    public int points = 0;

    public void addPoint(int value)
    {
        points += value;
        Debug.Log("Player dapat poin" + points);
    }
}
