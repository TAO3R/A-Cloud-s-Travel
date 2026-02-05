using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rock : MonoBehaviour
{
    public Sprite hiddenPool;

    public void RockCollapse()
    {
        gameObject.GetComponent<SpriteRenderer>().sprite = hiddenPool;
        gameObject.tag = "Pool";
    }
}
