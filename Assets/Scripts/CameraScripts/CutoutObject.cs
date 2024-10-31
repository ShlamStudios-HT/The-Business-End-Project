using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cutout : MonoBehaviour
{
    [SerializeField] private Transform targetObject;
    [SerializeField] private LayerMask wallMask;

    private Camera mainCamera;
    private bool isHittingPlayer;


    private void Awake()
    {
        targetObject = GameObject.FindGameObjectWithTag("Player").transform;

        mainCamera = GetComponent<Camera>();
    }

    // Update is called once per frame
    void Update()
    {
        if(targetObject == null)
        {
            targetObject = GameObject.FindGameObjectWithTag("Player").transform;
        }
        RaycastHit hit;
        Vector3 dir = targetObject.position - mainCamera.transform.position;
        Debug.DrawRay(mainCamera.transform.position, dir, Color.blue);

        Vector2 cutoutPos = mainCamera.WorldToViewportPoint(targetObject.position);
        cutoutPos.y /= (Screen.width / Screen.height);

        Vector3 offset = targetObject.position - transform.position;
        RaycastHit[] hitObjects = Physics.RaycastAll(transform.position, offset, offset.magnitude, wallMask);

        //checks if the player is seen or not through raycast
        if (Physics.Raycast(mainCamera.transform.position, dir, out hit))
        {
            //Debug.Log(hit.collider.gameObject.CompareTag("Player").ToString());
            if(hit.collider.gameObject.CompareTag("Player") == true)
            {
                notThroughWall();
            }
            else
            {
                throughWall();
                //Debug.Log(isHittingPlayer.ToString());
            }
        }



    }

    //function to change the shader settings to make a cutout in that wall
    void throughWall()
    {
        Vector2 cutoutPos = mainCamera.WorldToViewportPoint(targetObject.position);
        cutoutPos.y /= (Screen.width / Screen.height);

        Vector3 offset = targetObject.position - transform.position;
        RaycastHit[] hitObjects = Physics.RaycastAll(transform.position, offset, offset.magnitude, wallMask);

        for (int i = 0; i < hitObjects.Length; i++)
        {
            Material[] materials = hitObjects[i].transform.GetComponent<Renderer>().materials;

            for (int m = 0; m < materials.Length; m++)
            {
                if(isHittingPlayer != true)
                {
                    materials[m].SetVector("_CutoutPos", cutoutPos);
                    materials[m].SetFloat("_CutoutSize", 0.4f);
                    materials[m].SetFloat("_FalloffSize", 0.05f);
                    //Debug.Log("Making walls invisible");
                }

            }
        }
    }

    //function to change the shader settings and sets the cutout to 0 which makes it disappear
    void notThroughWall()
    {
        Vector2 cutoutPos = mainCamera.WorldToViewportPoint(targetObject.position);
        cutoutPos.y /= (Screen.width / Screen.height);

        Vector3 offset = targetObject.position - transform.position;
        Quaternion rotation = Quaternion.LookRotation((targetObject.position - transform.position).normalized);
        Vector3 halfExtents = new Vector3(1, 1, (transform.position - targetObject.transform.position).magnitude) / 4;
        RaycastHit[] hitObjects = Physics.BoxCastAll(transform.position, Vector3.forward, halfExtents, rotation, offset.magnitude, wallMask);

        for (int i = 0; i < hitObjects.Length; i++)
        {
            Material[] materials = hitObjects[i].transform.GetComponent<Renderer>().materials;

            for (int m = 0; m < materials.Length; m++)
            {
                materials[m].SetVector("_CutoutPos", cutoutPos);
                materials[m].SetFloat("_CutoutSize", 0.0f);
                materials[m].SetFloat("_FalloffSize", 0.05f);
                //Debug.Log("Making walls visible");
            }
        }
    }
}
