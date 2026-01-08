using UnityEngine;

public class Food : MonoBehaviour
{
    public BoxCollider2D gridArea;

    void Start()
    {
        RandomPosition();
    }

    public void RandomPosition()
    {
        int x = Mathf.RoundToInt(Random.Range(
            gridArea.bounds.min.x,
            gridArea.bounds.max.x
        ));

        int y = Mathf.RoundToInt(Random.Range(
            gridArea.bounds.min.y,
            gridArea.bounds.max.y
        ));

        transform.position = new Vector3(x, y, 0);
    }
}
