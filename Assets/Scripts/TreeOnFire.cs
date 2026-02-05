using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TreeOnFire : MonoBehaviour
{
    public GameObject Tree;

    private void OnDestroy()
    {
        Instantiate(Tree, transform.position, Quaternion.identity);
    }
}
