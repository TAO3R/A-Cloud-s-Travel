using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TreeSafe : MonoBehaviour
{
    public Sprite treeSafe, treeOnFire;

    public bool onFireAtStart;

    private void Awake()
    {
        if (onFireAtStart)
        { Ignite(); }
        else
        { FlameExtinguish(); }
    }

    public void Ignite()
    {
        gameObject.GetComponent<SpriteRenderer>().sprite = treeOnFire;
        gameObject.tag = "TreeOnFire";
    }

    public void FlameExtinguish()
    {
        gameObject.GetComponent<SpriteRenderer>().sprite = treeSafe;
        gameObject.tag = "Tree";
    }
}
