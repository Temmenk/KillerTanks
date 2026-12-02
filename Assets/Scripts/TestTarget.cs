using UnityEngine;

public class TestTarget : MonoBehaviour
{
    public bool disabled = false;

    public void AcceptHit()
    {
        disabled = true;
        GetComponent<Renderer>().material.color = Color.red;
    }
}