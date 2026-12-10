using UnityEngine;
using UnityEngine.SceneManagement;

public class Respawn : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        Debug.Log("HERE");
        GameUI.instance.ResetLevel(false);
    }
}
