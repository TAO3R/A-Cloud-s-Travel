using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Grids_1_3 : MonoBehaviour
{
    public static Transform[] grids;
    public static float horiLowLimit, horiHighLimit, verLowLimit, verHighLimit;
    public static int width = 11;

    private void Awake()
    {
        grids = new Transform[transform.childCount];
        for (int i = 0; i < grids.Length; i++)
        {
            grids[i] = transform.GetChild(i);
        }

        horiLowLimit = grids[0].position.x;
        verHighLimit = grids[0].position.y;
        horiHighLimit = grids[grids.Length - 1].position.x;
        verLowLimit = grids[grids.Length - 1].position.y;
    }
}
