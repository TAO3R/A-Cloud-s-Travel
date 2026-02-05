using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class House : MonoBehaviour
{
    public Sprite house, houseOnFire;

    public LevelManager levelManagerScript;

    private void Start()
    {
        levelManagerScript = GameObject.Find("LevelManager").GetComponent<LevelManager>();
        
        if (gameObject.tag == "HouseOnFire")
        {
            levelManagerScript.houseOnFire += 1;
        }
    }

    public void Ignite()
    {
        gameObject.GetComponent<SpriteRenderer>().sprite = houseOnFire;
        gameObject.tag = "HouseOnFire";
        levelManagerScript.houseOnFire += 1;
    }

    public void FlameExtinguished()
    {
        gameObject.GetComponent<SpriteRenderer>().sprite = house;
        gameObject.tag = "House";
        levelManagerScript.houseOnFire -= 1;
    }
}
