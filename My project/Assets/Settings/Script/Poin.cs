using System.Drawing;
using UnityEngine;

public class Orange  : MonoBehaviour
{
    public int pointValue = 1;



    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Point point = collision.GetComponent<Point>();
            if (point != null)

            {
                point.addPoint(pointValue);
            }

            Destroy(gameObject);
        }

    }
}
