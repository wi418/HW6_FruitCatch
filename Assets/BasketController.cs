using UnityEngine;

public class BasketController : MonoBehaviour
{
    void Update()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        Plane plane = new Plane(Vector3.up, Vector3.zero);

        if (plane.Raycast(ray, out float distance))
        {
            Vector3 pos = ray.GetPoint(distance);

            pos.x = Mathf.Clamp(pos.x, -3f, 3f);
            pos.z = Mathf.Clamp(pos.z, -3f, 3f);

            transform.position = new Vector3(pos.x, 0, pos.z);
        }
    }
}