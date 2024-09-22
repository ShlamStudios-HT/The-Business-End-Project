using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallScript : MonoBehaviour
{
    public Transform targetObject;
    Renderer renderController;
    Camera mainCamera;
    Material material;

    private void Awake()
    {
        {
            mainCamera = GetComponent<Camera>();
            renderController = GetComponent<Renderer>();
        }
    }

    public void hideWall()
    {
        Vector2 cutoutPos = mainCamera.WorldToViewportPoint(targetObject.position);
        cutoutPos.y /= (Screen.width / Screen.height);

        material = renderController.material;
        material.SetVector("_CutoutPos", cutoutPos);
        material.SetFloat("_CutoutSize", 0.9f);
        material.SetFloat("_FalloffSize", 0.05f);
    }

    public void showWall()
    {
        Vector2 cutoutPos = mainCamera.WorldToViewportPoint(targetObject.position);
        cutoutPos.y /= (Screen.width / Screen.height);

        material = renderController.material;
        material.SetVector("_CutoutPos", cutoutPos);
        material.SetFloat("_CutoutSize", 0.0f);
        material.SetFloat("_FalloffSize", 0.0f);
    }
}
