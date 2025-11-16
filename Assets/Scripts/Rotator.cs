using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Rotator : MonoBehaviour
{
    public float sensitivity = 0.3f;
    float rotation_x,
        rotation_y,
        prev_position_x,
        prev_position_y,
        delta_position_x,
        delta_position_y = 0;

    void Update()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                prev_position_x = touch.position.x;
                prev_position_y = touch.position.y;
            }
            if (touch.phase == TouchPhase.Moved) //TODO fix this it's reverse when object is fasing the other was
            //TODO add max rotation
            {
                delta_position_x = touch.position.x - prev_position_x;
                delta_position_y = touch.position.y - prev_position_y;

                rotation_x += delta_position_x * sensitivity;
                rotation_y += delta_position_y * sensitivity;

                gameObject.transform.rotation = Quaternion.Euler(-rotation_y, -rotation_x, 0f);
                // transform.Rotate(-delta_position_y, delta_position_x, 0f, Space.World);

                prev_position_x = touch.position.x;
                prev_position_y = touch.position.y;
            }
        }
    }
}
