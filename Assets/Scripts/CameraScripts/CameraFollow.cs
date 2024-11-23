using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public static CameraFollow mainCamera;
    public GameObject camTarget;
    public float pLerp = 0.02f;
    public float rLerp = 0.01f;


    [SerializeField]
    private Transform target;

    [SerializeField]
    private Vector3 offsetPosition;

    [SerializeField]
    private Space offsetPositionSpace = Space.Self;

    [SerializeField]
    private bool lookAt = true;
    public bool aimMode;
    private void Awake()
    {
        //if (mainCamera != null) {
        //    Destroy(this.gameObject);
        //}
        //else
        //{
        //    mainCamera = this;
        //    DontDestroyOnLoad(gameObject);
        //}
        camTarget = GameObject.FindGameObjectWithTag("Back");
        target = GameObject.FindGameObjectWithTag("Player").transform;
        
    }
    private void Update()
    {
        if(camTarget == null)
        {
            camTarget = GameObject.FindGameObjectWithTag("Back");
            target = GameObject.FindGameObjectWithTag("Player").transform;
        }
        if (aimMode && camTarget != null && target != null)
        {
            transitionCam();
            pLerp = 0.08f;
            rLerp = 0.08f;
            

        }
        else
        {
            pLerp = 0.09f;
            rLerp = 0.09f;
            Refresh();
        }
    }

    public void transitionCam()
    {
        transform.position = Vector3.Lerp(transform.position, camTarget.transform.position, pLerp);
        transform.rotation = Quaternion.Lerp(transform.rotation, camTarget.transform.rotation, rLerp);
        if (this.transform == camTarget.transform)
        {
            this.gameObject.SetActive(true);
        }
    }

    public void Refresh()
    {
        if (target == null)
        {
            camTarget = GameObject.FindGameObjectWithTag("Back");
            target = GameObject.FindGameObjectWithTag("Player").transform;
            Debug.LogWarning("Missing target ref !", this);

            return;
        }

        if(this.transform.position != target.TransformPoint(offsetPosition))
        {
            transform.position = Vector3.Lerp(transform.position, target.TransformPoint(offsetPosition), pLerp);
        }
        // compute position
        else if (offsetPositionSpace == Space.Self)
        {
            transform.position = target.TransformPoint(offsetPosition);
        }
        else
        {
            transform.position = target.position + offsetPosition;
        }

        // compute rotation
        if (lookAt)
        {
            transform.LookAt(target);
        }
        else
        {
            transform.rotation = target.rotation;
        }
    }
}
