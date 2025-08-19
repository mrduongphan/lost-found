using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal.Internal;

public class FaceCamera : MonoBehaviour
{
    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;
    }

    void LateUpdate()
    {
        if (mainCamera == null) return;
        Quaternion camRot = mainCamera.transform.rotation;

        // Xoá nghiêng theo trục X và Z để giữ canvas thẳng đứng (song song mặt camera nhưng không nghiêng)
        Vector3 euler = camRot.eulerAngles;
        euler.x = 0f;
        euler.z = 0f;
        euler.y =0; // Đảo ngược hướng nhìn để mặt canvas luôn hướng về camera

        transform.rotation = Quaternion.Euler(euler);
    }
}
