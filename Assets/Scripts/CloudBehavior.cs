using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloudBehavior : MonoBehaviour
{   // Should be attached to three ground colliders
    public KeyCode act;
    private CircleCollider2D cld;
    public bool effective;
    public string cloudType;
    [Space(10)]
    public GameObject cloud;
    private IsometricCloudMove cloudScript;
    public AudioSource rainfallsound;
    public GameObject rainprefab,raintarget,Thunderprefab;
    public GameObject[]raingrid;
    public GameObject[]Thundergrid;

    
    void Start()
    {
        // Add a circle collider instead of using the polygon collider, which is constantly enabled for pool detection
        if (gameObject.GetComponent<CircleCollider2D>() != null)
        {
            cld = gameObject.GetComponent<CircleCollider2D>();
        }
        cld.enabled = false;
        effective = false;
        GetCloudType();

        cloudScript = cloud.GetComponent<IsometricCloudMove>();
    }

    void Update()
    {
        if (!cloudScript.isMoving && !cloudScript.isBlownByWind)
        {
            GetInput();
        }
        ReleaseInput();
    }

    public void GetInput()  // Enable behavior trigger collider when the correpsonding keys are pressed
    {
        GetCloudType();
        if (Input.GetKeyDown(act) && cloudType != "DefaultCloud")
        {
            // Enabling the collider that fits the currentScale of the cloud
            if (gameObject.tag == "Ground_3x3" && cloudScript.currentScale == 3 ||
                gameObject.tag == "Ground_2x2" && cloudScript.currentScale == 2 || 
                gameObject.tag == "Ground_1x1" && cloudScript.currentScale == 1)
            cld.enabled = true;
            effective = true;

            switch (cloudType)
            {
                case "Cumulonimbus":
                    Rain();
                    break;
                case "ThunderCloud":
                    ThunderStrike();
                    break;
                case "ThunderStorm":
                    Rain();
                    ThunderStrike();
                    break;
                default:
                    break;
            }
        }
    }

    public void ReleaseInput()  // Disable behavior trigger collider when the correpsonding keys are released
    {
        if (Input.GetKeyUp(act) && cld.enabled == true)
        {
            cld.enabled = false;
            effective = false;
        }
    }

    public void GetCloudType()  // Get the current cloud type
    {
        cloudType = cloud.tag;
    }

    public void Rain()
    {
        // A switch statement that ensures the animation to be played corresponds to cloud's current scale
        // Rain animation
        rainfallsound.Play();
        switch(cloudScript.currentScale)
        {
            case(3):
              Instantiate(rainprefab,raingrid[0].transform.position+new Vector3(0.42f,0.238f,0), Quaternion.identity);
              Instantiate(rainprefab,raingrid[0].transform.position+new Vector3(0.42f,-0.83f,0), Quaternion.identity);
              Instantiate(rainprefab,raingrid[1].transform.position+new Vector3(0.31f,-0.79f,0), Quaternion.identity);
              Instantiate(rainprefab,raingrid[1].transform.position+new Vector3(0.31f,0.158f,0), Quaternion.identity);
              Instantiate(rainprefab,raingrid[2].transform.position+new Vector3(0.358f,-0.8f,0), Quaternion.identity);
              Instantiate(rainprefab,raingrid[2].transform.position+new Vector3(0.358f,0.198f,0), Quaternion.identity);
              Instantiate(rainprefab,raingrid[3].transform.position+new Vector3(0.152f,-0.78f,0), Quaternion.identity);
              Instantiate(rainprefab,raingrid[3].transform.position+new Vector3(0.152f,0.16f,0), Quaternion.identity);
              Instantiate(rainprefab,raingrid[4].transform.position+new Vector3(0.13f,0.11f,0), Quaternion.identity);
              Instantiate(rainprefab,raingrid[4].transform.position+new Vector3(0.13f,-0.89f,0), Quaternion.identity);
               
               break;
            case(2):
              Instantiate(rainprefab,raingrid[0].transform.position+new Vector3(0.42f,0.238f,0), Quaternion.identity);
              Instantiate(rainprefab,raingrid[0].transform.position+new Vector3(0.42f,-0.83f,0), Quaternion.identity);
              Instantiate(rainprefab,raingrid[1].transform.position+new Vector3(0.31f,-0.79f,0), Quaternion.identity);
              Instantiate(rainprefab,raingrid[1].transform.position+new Vector3(0.31f,0.158f,0), Quaternion.identity);
              Instantiate(rainprefab,raingrid[5].transform.position+new Vector3(0.31f,0.158f,0), Quaternion.identity);
              Instantiate(rainprefab,raingrid[5].transform.position+new Vector3(0.31f,-1.0f,0), Quaternion.identity);
               break;
            case(1):
              Instantiate(rainprefab,raingrid[0].transform.position+new Vector3(0.42f,0.238f,0), Quaternion.identity);
              Instantiate(rainprefab,raingrid[0].transform.position+new Vector3(0.42f,-0.83f,0), Quaternion.identity);
               break;
        }
    }

    public void ThunderStrike()
    {
        // A switch statement that ensures the animation to be played corresponds to cloud's current scale
        // Thunder strike animation
        switch(cloudScript.currentScale)
        {
            case(3):
              Instantiate(Thunderprefab,Thundergrid[0].transform.position+new Vector3(5f,3f,0), Quaternion.identity);
              Debug.Log("Thunder");
               
               break;
            case(2):
              Instantiate(Thunderprefab,Thundergrid[0].transform.position+new Vector3(0f,0f,0), Quaternion.identity);
               break;
            case(1):
              Instantiate(Thunderprefab,Thundergrid[1].transform.position+new Vector3(0f,0f,0), Quaternion.identity);
               break;
    }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        /*if (!effective) { return; }
        effective = false;  // Make sure the collision only happens once between GetKeyDown and GetKeyUp*/

        if (gameObject.GetComponent<CircleCollider2D>().enabled == false) { return; }

        GetCloudType();

        switch (cloudType, other.gameObject.tag)
        {
            case ("Cumulonimbus", "HouseOnFire"):
                other.GetComponent<House>().FlameExtinguished();
                break;
            case ("Cumulonimbus", "TreeOnFire"):
                other.GetComponent<TreeSafe>().FlameExtinguish();
                break;
            case ("ThunderCloud", "House"):
                other.GetComponent<House>().Ignite();
                break;
            case ("ThunderCloud", "Rock"):
                other.GetComponent<Rock>().RockCollapse();
                break;
            case ("ThunderCloud", "Windmill"):
                other.GetComponent<Windmill>().WindmillCollapse();
                break;
            case ("ThunderCloud", "Tree"):
                other.GetComponent<TreeSafe>().Ignite();
                break;
            case ("ThunderStorm", "HouseOnFire"):
                other.GetComponent<House>().FlameExtinguished();
                break;
            case ("ThunderStorm", "TreeOnFire"):
                other.GetComponent<TreeSafe>().FlameExtinguish();
                break;
            case ("ThunderStorm", "Rock"):
                other.GetComponent<Rock>().RockCollapse();
                break;
            case ("ThunderStorm", "Windmill"):
                other.GetComponent<Windmill>().WindmillCollapse();
                break;
        }
    }
}
