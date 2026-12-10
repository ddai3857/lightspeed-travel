using System.Runtime.InteropServices;
using Mono.Cecil.Cil;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class Grapple : MonoBehaviour
{
    Camera cameraChild;
    Rigidbody rigBod;
    // Grapple things
    [SerializeField] GameObject grapplingHook;
    [SerializeField] LineRenderer grappleLine;



    [SerializeField] float maxGrappleDist = 50f;

    Vector3 grappleTargetPoint = Vector3.zero;
    Vector3 grappleStartPoint = Vector3.zero;
    Vector3 grappleInitialDirection = Vector3.zero;
    LayerMask grappleLayerMask;

    float grappleDistance = 0; // Target - Start for easier math
    float grappleLerp = 0f; // Goes from 0 -> 1 per delta time
    [SerializeField] float grapplePullSpeed = 10f;
    [SerializeField] float grappleSpeed = 100;
    public bool grappleHit = false;

    GameObject hitLoc; // A gameobj we make to store hit location on a moving obj
    GameObject hitObj; // Thing we hit
    int hitObjLayer;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InputAction grapple_pressed = InputSystem.actions.FindAction("Attack");

        cameraChild = GetComponentInChildren<Camera>();
        rigBod = GetComponent<Rigidbody>();

        grapple_pressed.started += GrappleStart;
        grapple_pressed.canceled += GrappleFinished;
        grapple_pressed.Enable();

        grappleLine.enabled = false;

        // Add other layers that can't be detected by grappling here by ~ those bits out
        grappleLayerMask = ~LayerMask.GetMask("GrappleTransparent");
    }

    void OnDestroy()
    {
        InputAction grapple_pressed = InputSystem.actions.FindAction("Attack");

        grapple_pressed.started -= GrappleStart;
        grapple_pressed.canceled -= GrappleFinished;
    }

    // Mouse down
    void GrappleStart(InputAction.CallbackContext context)
    {
        Debug.Log("Start grapple");
        SettingsUI.instance.PlayGrappleFire();
        grappleStartPoint = grapplingHook.transform.position;
        grappleInitialDirection = grapplingHook.transform.forward;

        grappleTargetPoint = grapplingHook.transform.position + grappleInitialDirection * maxGrappleDist;
        grappleLine.enabled = true;

        grappleDistance = (grappleTargetPoint-grappleStartPoint).magnitude;
    }

    // Mouse release
    void GrappleFinished(InputAction.CallbackContext context)
    {
        Debug.Log("Finish grapple");
        ResetGrapple();
    }

    void ResetGrapple()
    {
        grappleLine.enabled = false;
        grappleHit = false;
        grappleLerp = 0f;

        hitObj = null;
        if (hitLoc)
        {
            Destroy(hitLoc);
            hitLoc = null;
        }

        transform.parent = null;
    }

    void GrapplePull()
    {
        Vector3 direction = grappleLine.GetPosition(1) - grappleLine.GetPosition(0);

        Vector3 addedLinvelocity = direction.normalized * grapplePullSpeed * Mathf.Clamp01(direction.magnitude);;
        rigBod.AddForce(addedLinvelocity, ForceMode.Force);
    }


    // Update is called once per frame
    void LateUpdate()
    {
        if (grappleLine.enabled)
        {
            if (grappleLerp < 1) // Firing the grappling hook
            {
                Vector3 previousPosition = Vector3.Lerp(
                    grappleStartPoint,
                    grappleTargetPoint,
                    grappleLerp
                );

                grappleLerp = Mathf.Clamp01(
                    grappleLerp + Time.deltaTime
                    * grappleSpeed / grappleDistance
                );

                Vector3 nextPosition = Vector3.Lerp(
                    grappleStartPoint,
                    grappleTargetPoint,
                    grappleLerp
                );

                grappleLine.SetPosition(1, nextPosition);

                float travelDistance = Vector3.Distance(
                    previousPosition, nextPosition
                );

                if (Physics.Raycast(previousPosition, grappleInitialDirection, out RaycastHit hit, travelDistance, grappleLayerMask))
                {
                    hitObjLayer = hit.transform.gameObject.layer;
                    Debug.Log(hitObjLayer);

                    grappleTargetPoint = hit.point;
                    Debug.Log("Hit " + grappleTargetPoint);
                    grappleLine.enabled = true;
                    grappleHit = true;
                    hitObj = hit.transform.gameObject;
                    
                    hitLoc = new GameObject("HitPoint");
                    hitLoc.transform.parent = hitObj.transform; 
                    hitLoc.transform.position = hit.point;

                    grappleLerp = 1;
                    if (SettingsUI.instance)

                    if (hitObjLayer != LayerMask.NameToLayer("Ungrappleable"))
                    {
                        SettingsUI.instance.PlayGrappleHit();
                    }
                }
            }
            else
            {
                // Reset if obj hit is destroyed or no hit or hit ungrappleable walls
                if (!grappleHit || !hitObj || hitObjLayer == LayerMask.NameToLayer("Ungrappleable"))
                {
                    Debug.Log("No hit so resetting");
                    Debug.Log(grappleHit + " " + hitObj);
                    ResetGrapple();
                }
                else
                {
                    grappleLine.SetPosition(1, hitLoc.transform.position);
                    GrapplePull();  
                }
            }

            // Also move start to where player is now
            grappleLine.SetPosition(0, grapplingHook.transform.position);
        }
    }
}
