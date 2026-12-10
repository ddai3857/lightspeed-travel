using System.Collections;
using UnityEngine;

public class DashPowerUp : MonoBehaviour
{
    [SerializeField] float stop_duration;
    [SerializeField] float dash_distance;
    [SerializeField] float speed;
    [SerializeField] float time_scale;
    [SerializeField] LayerMask mask;
    GameObject point;
    GameObject field;
    bool powered_up = false;
    static bool activated = false;

    void Start()
    {
        point = transform.GetChild(0).gameObject;
        point.SetActive(false);

        // field = transform.GetChild(1).gameObject;
        // field.transform.localScale = dash_distance * Vector3.one;
        // field.SetActive(false);
    }

    void Update()
    {
        if (point.activeSelf)
        {
            point.transform.position = PlayerMovement.instance.cam.transform.position + GetHitDistance() * PlayerMovement.instance.cam.transform.forward;
            // field.transform.position = PlayerMovement.instance.cam.transform.position;
        }

        Debug.Log("TIMESCALE: " + Time.timeScale);
    }

    void FixedUpdate()
    {
        if (powered_up)
        {
            if (!activated)
            {
                powered_up = false;
                StartCoroutine(Activate());
            }
        }
    }

    IEnumerator Activate()
    {
        // Pause time to let player move camera and disable gravity
        GetComponent<MeshRenderer>().enabled = false;
        GetComponent<Collider>().enabled = false;


        activated = true;
        point.SetActive(true);
        point.transform.localScale = PlayerMovement.instance.col.radius * Vector3.one;
        // field.SetActive(true);

        float prev_time_scale = Time.timeScale;
        Time.timeScale = time_scale;

        Rigidbody rb = PlayerMovement.instance.gameObject.GetComponent<Rigidbody>();

        rb.useGravity = false;

        yield return new WaitForSecondsRealtime(stop_duration);

        // Set the player's velocity and resume time
        rb.linearVelocity = PlayerMovement.instance.cam.transform.forward * speed;

        float prev_damping = rb.linearDamping;
        rb.linearDamping = 0;


        point.SetActive(false);
        // field.SetActive(false);
        Time.timeScale = prev_time_scale;

        PlayerMovement.instance.is_dashing = true;

        yield return new WaitForSeconds(GetHitDistance() / speed + 1/speed);

        // Reset player velocity and enable gravity

        Debug.Log("DONE");

        rb.useGravity = true;
        rb.linearDamping = prev_damping;
        rb.linearVelocity = Vector3.zero;

        PlayerMovement.instance.is_dashing = false;

        activated = false;
        Destroy(gameObject);
    }

    float GetHitDistance()
    {
        float draw_distance = dash_distance;
        if (Physics.Raycast(
            PlayerMovement.instance.cam.transform.position,
            PlayerMovement.instance.cam.transform.forward,
            out RaycastHit hit, dash_distance,
            mask))
        {
            draw_distance = hit.distance;
        }

        return draw_distance;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out PlayerMovement p))
        {
            powered_up = true;
        }
    }
}
