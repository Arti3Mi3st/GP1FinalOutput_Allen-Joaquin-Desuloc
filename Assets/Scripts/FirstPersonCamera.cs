using UnityEngine;

public class FirstPersonCamera : MonoBehaviour
{
    public float sensitivityX = 100f;

    private float yRotation;

    private void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * sensitivityX * Time.deltaTime;

        yRotation += mouseX;

        transform.rotation = Quaternion.Euler(0f, yRotation, 0f);
    }
}
