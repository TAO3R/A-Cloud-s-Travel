using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fire : MonoBehaviour
{
    public GameObject house;

    private void OnDestroy()
    {
        Instantiate(house, transform.position, Quaternion.identity);
    }
}
