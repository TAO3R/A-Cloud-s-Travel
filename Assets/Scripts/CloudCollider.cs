using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloudCollider : MonoBehaviour
{   // Should be attached to all six empty gameobjects that hold cloud's all colliders
    public GameObject cloud;
    private IsometricCloudMove cloudScript;

    private float gridTravelDis;
    public AudioSource Chargecollectsound;
    public AudioSource Steamcollectsound;
    void Start()
    {
        cloudScript = cloud.GetComponent<IsometricCloudMove>();
        gridTravelDis = Vector3.Distance(new Vector3(0, 0, 0), new Vector3(0.5f, 0.25f, 0));
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        switch (gameObject.tag)
        {
            case ("Sky_3x3"):
                switch (other.gameObject.tag)
                {
                    case ("Wind"):  // Being blown backwards till completely exits the wind field
                        if (cloudScript.windBlownPos != new Vector3(0, 0, 233)) { return; }

                        // Determines from which direction the cloud enters the wind field
                        switch (cloud.transform.position.x > cloudScript.targetPos.x, cloud.transform.position.y > cloudScript.targetPos.y)
                        {
                            case (true, true):  // Enters the wind field from the 1st quadrant
                                float dis_1 = Vector3.Distance(cloudScript.targetPos, cloud.transform.position);
                                if ((2 * gridTravelDis < dis_1) && (dis_1 < 3 * gridTravelDis))
                                {
                                    if (cloudScript.shrinkStep == 1)
                                    {
                                        cloudScript.windBlownPos = cloudScript.targetPos + new Vector3(1f, 0.5f, 0);
                                    }
                                    else
                                    {
                                        cloudScript.windBlownPos = cloudScript.targetPos + new Vector3(1.5f, 0.75f, 0);
                                    }
                                }
                                else if ((1 * gridTravelDis < dis_1) && (dis_1 < 2 * gridTravelDis))
                                {
                                    if (cloudScript.shrinkStep == 1)
                                    {
                                        cloudScript.windBlownPos = cloudScript.targetPos + new Vector3(0.5f, 0.25f, 0);
                                    }
                                    else
                                    {
                                        cloudScript.windBlownPos = cloudScript.targetPos + new Vector3(1f, 0.5f, 0);
                                    }
                                }
                                else if ((0 * gridTravelDis < dis_1) && (dis_1 < 1 * gridTravelDis))
                                {
                                    if (cloudScript.shrinkStep == 1)
                                    {
                                        // No need to move as the cloud gets out of the wind field after shrink
                                    }
                                    else
                                    {
                                        cloudScript.windBlownPos = cloudScript.targetPos + new Vector3(0.5f, 0.25f, 0);
                                    }
                                }
                                break;
                            case (false, true): // Enters the wind field from the 2nd quadrand
                                float dis_2 = Vector3.Distance(cloudScript.targetPos, cloud.transform.position);
                                if ((2 * gridTravelDis < dis_2) && (dis_2 < 3 * gridTravelDis))
                                {
                                    cloudScript.windBlownPos = cloudScript.targetPos + new Vector3(-1.5f, 0.75f, 0);
                                }
                                else if ((1 * gridTravelDis < dis_2) && (dis_2 < 2 * gridTravelDis))
                                {
                                    cloudScript.windBlownPos = cloudScript.targetPos + new Vector3(-1f, 0.5f, 0);
                                }
                                else if ((0 * gridTravelDis < dis_2) && (dis_2 < 1 * gridTravelDis))
                                {
                                    cloudScript.windBlownPos = cloudScript.targetPos + new Vector3(-0.5f, 0.25f, 0);
                                    Debug.Log("d");
                                }
                                break;
                            case (false, false): // Enters the wind field from the 3rd quadrand
                                float dis_3 = Vector3.Distance(cloudScript.targetPos, cloud.transform.position);
                                if ((2 * gridTravelDis < dis_3) && (dis_3 < 3 * gridTravelDis))
                                {
                                    cloudScript.windBlownPos = cloudScript.targetPos + new Vector3(-1.5f, -0.75f, 0);
                                }
                                else if ((1 * gridTravelDis < dis_3) && (dis_3 < 2 * gridTravelDis))
                                {
                                    cloudScript.windBlownPos = cloudScript.targetPos + new Vector3(-1f, -0.5f, 0);
                                }
                                else if ((0 * gridTravelDis < dis_3) && (dis_3 < 1 * gridTravelDis))
                                {
                                    cloudScript.windBlownPos = cloudScript.targetPos + new Vector3(-0.5f, -0.25f, 0);
                                }
                                break;
                            case (true, false): // Enters the wind field from the 4th quadrand
                                float dis_4 = Vector3.Distance(cloudScript.targetPos, cloud.transform.position);
                                if ((2 * gridTravelDis < dis_4) && (dis_4 < 3 * gridTravelDis))
                                {
                                    if (cloudScript.shrinkStep == 1)
                                    {
                                        cloudScript.windBlownPos = cloudScript.targetPos + new Vector3(1f, -0.5f, 0);
                                    }
                                    else
                                    {
                                        cloudScript.windBlownPos = cloudScript.targetPos + new Vector3(1.5f, -0.75f, 0);
                                    }
                                }
                                else if ((1 * gridTravelDis < dis_4) && (dis_4 < 2 * gridTravelDis))
                                {
                                    if (cloudScript.shrinkStep == 1)
                                    {
                                        cloudScript.windBlownPos = cloudScript.targetPos + new Vector3(0.5f, -0.25f, 0);
                                    }
                                    else
                                    {
                                        cloudScript.windBlownPos = cloudScript.targetPos + new Vector3(1f, -0.5f, 0);
                                    }
                                }
                                else if ((0 * gridTravelDis < dis_4) && (dis_4 < 1 * gridTravelDis))
                                {
                                    if (cloudScript.shrinkStep == 1)
                                    {
                                        // No need to move as the cloud gets out of the wind field after shrink
                                    }
                                    else
                                    {
                                        cloudScript.windBlownPos = cloudScript.targetPos + new Vector3(0.5f, -0.25f, 0);
                                    }
                                }
                                break;
                        }

                        if (cloud.transform.position == cloudScript.targetPos)  // The cloud get inside the wind field due to expansion
                        {
                            if (transform.position.y > other.transform.position.y)
                            {
                                cloudScript.windBlownPos = cloudScript.targetPos + new Vector3(0.5f, 0.25f, 0);
                                Debug.Log("a");
                            }
                            else
                            {
                                cloudScript.windBlownPos = cloudScript.targetPos + new Vector3(0.5f, -0.25f, 0);
                                Debug.Log("b");
                            }
                            Debug.Log("c");
                        }

                        break;
                    case ("Charge"):
                        // Destroy the collided gameobject
                        Destroy(other.gameObject);  // Add a onDestroy to the collided gameobject (Animation)
                        Chargecollectsound.Play();
                        // Change cloud type and sprites
                        if (cloud.tag == "Cumulonimbus")
                        {
                            cloud.tag = "ThunderStorm";

                            // Turn 3x3 sprites into thunderstorm
                            cloud.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = cloudScript.cloudParts[9];
                            for (int i = 1; i <= 7; i++)
                            {
                                cloud.transform.GetChild(i).GetComponent<SpriteRenderer>().sprite = cloudScript.cloudParts[10];
                            }
                            cloud.transform.GetChild(8).GetComponent<SpriteRenderer>().sprite = cloudScript.cloudParts[11];

                            cloudScript.cloudShadow.sprite = cloudScript.shadowArr[6];  // Update shadow
                        }
                        else if (cloud.tag == "DefaultCloud")
                        {
                            cloud.tag = "ThunderCloud";

                            // Turn 3x3 sprites into thundercloud
                            cloud.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = cloudScript.cloudParts[6];
                            for (int i = 1; i <= 7; i++)
                            {
                                cloud.transform.GetChild(i).GetComponent<SpriteRenderer>().sprite = cloudScript.cloudParts[7];
                            }
                            cloud.transform.GetChild(8).GetComponent<SpriteRenderer>().sprite = cloudScript.cloudParts[8];

                            cloudScript.cloudShadow.sprite = cloudScript.shadowArr[3];  // Update shadow
                        }

                        // Reset transform step and update UI regardless of previous cloud types
                        cloudScript.transformStep = 4;
                        cloudScript.UpdateTransformStepUI(cloudScript.transformStep);
                        break;
                    
                    default:
                        break;
                }
                break;
            case ("Sky_2x2"):
                switch (other.gameObject.tag)
                {
                    case ("Wind"):  // Being blown backwards till completely exits the wind field
                        if (cloudScript.windBlownPos != new Vector3(0, 0, 233)) { return; }

                        // Determines from which direction the cloud enters the wind field
                        switch (cloud.transform.position.x > cloudScript.targetPos.x, cloud.transform.position.y > cloudScript.targetPos.y)
                        {
                            case (true, true):  // Enters the wind field from the 1st quadrant
                                float dis_1 = Vector3.Distance(cloudScript.targetPos, cloud.transform.position);
                                if ((1 * gridTravelDis < dis_1) && (dis_1 < 2 * gridTravelDis))
                                {
                                    if (cloudScript.shrinkStep == 1)
                                    {
                                        cloudScript.windBlownPos = cloudScript.targetPos + new Vector3(0.5f, 0.25f, 0);
                                    }
                                    else
                                    {
                                        cloudScript.windBlownPos = cloudScript.targetPos + new Vector3(1f, 0.5f, 0);
                                    }
                                }
                                else if ((0 * gridTravelDis < dis_1) && (dis_1 < 1 * gridTravelDis))
                                {
                                    if (cloudScript.shrinkStep == 1)
                                    {
                                        // No need to move as the cloud gets out of the wind field after shrink
                                    }
                                    else
                                    {
                                        cloudScript.windBlownPos = cloudScript.targetPos + new Vector3(0.5f, 0.25f, 0);
                                    }
                                }
                                break;
                            case (false, true): // Enters the wind field from the 2nd quadrand
                                float dis_2 = Vector3.Distance(cloudScript.targetPos, cloud.transform.position);
                                if ((1 * gridTravelDis < dis_2) && (dis_2 < 2 * gridTravelDis))
                                {
                                    cloudScript.windBlownPos = cloudScript.targetPos + new Vector3(-1f, 0.5f, 0);
                                }
                                else if ((0 * gridTravelDis < dis_2) && (dis_2 < 1 * gridTravelDis))
                                {
                                    cloudScript.windBlownPos = cloudScript.targetPos + new Vector3(-0.5f, 0.25f, 0);
                                }
                                break;
                            case (false, false): // Enters the wind field from the 3rd quadrand
                                float dis_3 = Vector3.Distance(cloudScript.targetPos, cloud.transform.position);
                                if ((1 * gridTravelDis < dis_3) && (dis_3 < 2 * gridTravelDis))
                                {
                                    cloudScript.windBlownPos = cloudScript.targetPos + new Vector3(-1f, -0.5f, 0);
                                }
                                else if ((0 * gridTravelDis < dis_3) && (dis_3 < 1 * gridTravelDis))
                                {
                                    cloudScript.windBlownPos = cloudScript.targetPos + new Vector3(-0.5f, -0.25f, 0);
                                }
                                break;
                            case (true, false): // Enters the wind field from the 4th quadrand
                                float dis_4 = Vector3.Distance(cloudScript.targetPos, cloud.transform.position);
                                if ((1 * gridTravelDis < dis_4) && (dis_4 < 2 * gridTravelDis))
                                {
                                    if (cloudScript.shrinkStep == 1)
                                    {
                                        cloudScript.windBlownPos = cloudScript.targetPos + new Vector3(0.5f, -0.25f, 0);
                                    }
                                    else
                                    {
                                        cloudScript.windBlownPos = cloudScript.targetPos + new Vector3(1f, -0.5f, 0);
                                    }
                                }
                                else if ((0 * gridTravelDis < dis_4) && (dis_4 < 1 * gridTravelDis))
                                {
                                    if (cloudScript.shrinkStep == 1)
                                    {
                                        // No need to move as the cloud gets out of the wind field after shrink
                                    }
                                    else
                                    {
                                        cloudScript.windBlownPos = cloudScript.targetPos + new Vector3(0.5f, -0.25f, 0);
                                    }
                                }
                                break;
                        }

                        if (cloud.transform.position == cloudScript.targetPos)  // The cloud get inside the wind field due to expansion
                        {
                            if (transform.position.y > other.transform.position.y)
                            {
                                cloudScript.windBlownPos = cloudScript.targetPos + new Vector3(0.5f, 0.25f, 0);
                            }
                            else
                            {
                                cloudScript.windBlownPos = cloudScript.targetPos + new Vector3(0.5f, -0.25f, 0);
                            }
                        }

                        break;
                    case ("Charge"):
                        // Destroy the collided gameobject
                        Destroy(other.gameObject);  // Add a onDestroy to the collided gameobject
                        Chargecollectsound.Play();
                        // Change cloud type and sprites
                        if (cloud.tag == "Cumulonimbus")
                        {
                            cloud.tag = "ThunderStorm";

                            // Turn 2x2 sprites into thunderstorm
                            cloud.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = cloudScript.cloudParts[9];
                            cloud.transform.GetChild(1).GetComponent<SpriteRenderer>().sprite = cloudScript.cloudParts[10];
                            cloud.transform.GetChild(3).GetComponent<SpriteRenderer>().sprite = cloudScript.cloudParts[10];
                            cloud.transform.GetChild(4).GetComponent<SpriteRenderer>().sprite = cloudScript.cloudParts[11];

                            cloudScript.cloudShadow.sprite = cloudScript.shadowArr[7];  // Update shadow
                        }
                        else if (cloud.tag == "DefaultCloud")
                        {
                            cloud.tag = "ThunderCloud";

                            // Turn 2x2 sprites into thundercloud 
                            cloud.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = cloudScript.cloudParts[6];
                            cloud.transform.GetChild(1).GetComponent<SpriteRenderer>().sprite = cloudScript.cloudParts[7];
                            cloud.transform.GetChild(3).GetComponent<SpriteRenderer>().sprite = cloudScript.cloudParts[7];
                            cloud.transform.GetChild(4).GetComponent<SpriteRenderer>().sprite = cloudScript.cloudParts[8];

                            cloudScript.cloudShadow.sprite = cloudScript.shadowArr[4];  // Update shadow
                        }

                        // Reset transform step and update UI regardless of previous cloud types
                        cloudScript.transformStep = 4;
                        cloudScript.UpdateTransformStepUI(cloudScript.transformStep);
                        break;
                    case ("Steam"):     // Expand
                        // Destroy the collided gameobject
                       // Destroy(other.gameObject);  // Add a onDestroy to the collided gameobject (Animation)
                        Steamcollectsound.Play();
                        // Set new scale if the cloud is not at maximum scale
                        if (cloudScript.currentScale <= 2)
                        { cloudScript.targetScale++; }
                        
                        // Reset shrink step and update shrinkStep UI regardless of currentScale
                        cloudScript.shrinkStep = 3;
                        cloudScript.UpdateShrinkStepUI(cloudScript.shrinkStep);

                        // Expand cloud arrording to target scale
                   
                        break;
                    default:
                        break;
                }
                break;
            case ("Sky_1x1"):
                switch (other.gameObject.tag)
                {
                    case ("Wind"):  // Being blown backwards till completely exits the wind field
                        if (cloudScript.windBlownPos != new Vector3(0, 0, 233)) { return; }

                        // Determines from which direction the cloud enters the wind field
                        switch (cloud.transform.position.x > cloudScript.targetPos.x, cloud.transform.position.y > cloudScript.targetPos.y)
                        {
                            case (true, true):  // Enters the wind field from the 1st quadrant
                                float dis_1 = Vector3.Distance(cloudScript.targetPos, cloud.transform.position);
                                if ((0 * gridTravelDis < dis_1) && (dis_1 < 1 * gridTravelDis))
                                {
                                    if (cloudScript.shrinkStep == 1)
                                    {
                                        // No need to move as the cloud dissipates after shrink
                                    }
                                    else
                                    {
                                        cloudScript.windBlownPos = cloudScript.targetPos + new Vector3(0.5f, 0.25f, 0);
                                    }
                                }
                                break;
                            case (false, true): // Enters the wind field from the 2nd quadrand
                                float dis_2 = Vector3.Distance(cloudScript.targetPos, cloud.transform.position);
                                if ((0 * gridTravelDis < dis_2) && (dis_2 < 1 * gridTravelDis) && cloudScript.shrinkStep != 1)
                                {
                                    cloudScript.windBlownPos = cloudScript.targetPos + new Vector3(-0.5f, 0.25f, 0);
                                }
                                break;
                            case (false, false): // Enters the wind field from the 3rd quadrand
                                float dis_3 = Vector3.Distance(cloudScript.targetPos, cloud.transform.position);
                                if ((0 * gridTravelDis < dis_3) && (dis_3 < 1 * gridTravelDis) && cloudScript.shrinkStep != 1)
                                {
                                    cloudScript.windBlownPos = cloudScript.targetPos + new Vector3(-0.5f, -0.25f, 0);
                                }
                                break;
                            case (true, false): // Enters the wind field from the 4th quadrand
                                float dis_4 = Vector3.Distance(cloudScript.targetPos, cloud.transform.position);
                                if ((0 * gridTravelDis < dis_4) && (dis_4 < 1 * gridTravelDis))
                                {
                                    if (cloudScript.shrinkStep == 1)
                                    {
                                        // No need to move as the cloud dissipates after shrink
                                    }
                                    else
                                    {
                                        cloudScript.windBlownPos = cloudScript.targetPos + new Vector3(0.5f, -0.25f, 0);
                                    }
                                }
                                break;
                        }
                        break;
                    case ("Charge"):
                        // Destroy the collided gameobject
                        Destroy(other.gameObject);  // Add a onDestroy to the collided gameobject
                        Chargecollectsound.Play();
                        // Change cloud type and sprites
                        if (cloud.tag == "Cumulonimbus")
                        {
                            cloud.tag = "ThunderStorm";

                            // Turn sprites into thunderstorm
                            cloud.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = cloudScript.cloudParts[9];

                            cloudScript.cloudShadow.sprite = cloudScript.shadowArr[8];  // Update shadow
                        }
                        else if (cloud.tag == "DefaultCloud")
                        {
                            cloud.tag = "ThunderCloud";

                            // Turn sprites into thundercloud 
                            cloud.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = cloudScript.cloudParts[6];

                            cloudScript.cloudShadow.sprite = cloudScript.shadowArr[5];  // Update shadow
                        }

                        // Reset transform step and update UI regardless of previous cloud types
                        cloudScript.transformStep = 4;
                        cloudScript.UpdateTransformStepUI(cloudScript.transformStep);
                        break;
                    case ("Steam"):     // Expand
                        // Destroy the collided gameobject
                        //Destroy(other.gameObject);  // Add a onDestroy to the collided gameobject (Animation)
                        Steamcollectsound.Play();
                        // Set new scale if the cloud is not at maximum scale
                        if (cloudScript.currentScale <= 2)
                        { cloudScript.targetScale++; }

                        // Reset shrink step and update shrinkStep UI regardless of currentScale
                        cloudScript.shrinkStep = 3;
                        cloudScript.shrinkText.text = cloudScript.shrinkStep.ToString();

                        // Expand cloud arrording to target scale
                        
                        break;
                    default:
                        break;
                }
                break;
            case ("Ground_3x3"):
                if (other.gameObject.tag == "Pool")
                {
                    // Change cloud type and sprites
                    if (cloud.tag == "ThunderCloud")
                    {
                        cloud.tag = "ThunderStorm";

                        // Turn 3x3 sprites into thunderstorm
                        cloud.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = cloudScript.cloudParts[9];
                        for (int i = 1; i <= 7; i++)
                        {
                            cloud.transform.GetChild(i).GetComponent<SpriteRenderer>().sprite = cloudScript.cloudParts[10];
                        }
                        cloud.transform.GetChild(8).GetComponent<SpriteRenderer>().sprite = cloudScript.cloudParts[11];

                        cloudScript.cloudShadow.sprite = cloudScript.shadowArr[6];  // Update shadow
                    }
                    else if (cloud.tag == "DefaultCloud")
                    {
                        cloud.tag = "Cumulonimbus";

                        // Turn 3x3 sprites into Cumulonimbus
                        cloud.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = cloudScript.cloudParts[3];
                        for (int i = 1; i <= 7; i++)
                        {
                            cloud.transform.GetChild(i).GetComponent<SpriteRenderer>().sprite = cloudScript.cloudParts[4];
                        }
                        cloud.transform.GetChild(8).GetComponent<SpriteRenderer>().sprite = cloudScript.cloudParts[5];

                        cloudScript.cloudShadow.sprite = cloudScript.shadowArr[0];  // Update shadow
                    }

                    // Reset transform step and update UI regardless of previous cloud types
                    cloudScript.transformStep = 4;
                    cloudScript.UpdateTransformStepUI(cloudScript.transformStep);
                    cloudScript.inPool = true;
                }
                break;
            case ("Ground_2x2"):
                if (other.gameObject.tag == "Pool")
                {
                    // Change cloud type and sprites
                    if (cloud.tag == "ThunderCloud")
                    {
                        cloud.tag = "ThunderStorm";

                        // Turn 2x2 sprites into thunderstorm
                        cloud.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = cloudScript.cloudParts[9];
                        cloud.transform.GetChild(1).GetComponent<SpriteRenderer>().sprite = cloudScript.cloudParts[10];
                        cloud.transform.GetChild(3).GetComponent<SpriteRenderer>().sprite = cloudScript.cloudParts[10];
                        cloud.transform.GetChild(4).GetComponent<SpriteRenderer>().sprite = cloudScript.cloudParts[11];

                        cloudScript.cloudShadow.sprite = cloudScript.shadowArr[7];  // Update shadow
                    }
                    else if (cloud.tag == "DefaultCloud")
                    {
                        cloud.tag = "Cumulonimbus";

                        // Turn 2x2 sprites into Cumulonimbus
                        cloud.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = cloudScript.cloudParts[3];
                        cloud.transform.GetChild(1).GetComponent<SpriteRenderer>().sprite = cloudScript.cloudParts[4];
                        cloud.transform.GetChild(3).GetComponent<SpriteRenderer>().sprite = cloudScript.cloudParts[4];
                        cloud.transform.GetChild(4).GetComponent<SpriteRenderer>().sprite = cloudScript.cloudParts[5];

                        cloudScript.cloudShadow.sprite = cloudScript.shadowArr[1];  // Update shadow
                    }

                    // Reset transform step and update UI regardless of previous cloud types
                    cloudScript.transformStep = 4;
                    cloudScript.UpdateTransformStepUI(cloudScript.transformStep);
                    cloudScript.inPool = true;
                }
                break;
            case ("Ground_1x1"):
                if (other.gameObject.tag == "Pool")
                {
                    // Change cloud type and sprites
                    if (cloud.tag == "ThunderCloud")
                    {
                        cloud.tag = "ThunderStorm";

                        // Turn 1x1 sprites into thunderstorm
                        cloud.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = cloudScript.cloudParts[9];

                        cloudScript.cloudShadow.sprite = cloudScript.shadowArr[8];  // Update shadow
                    }
                    else if (cloud.tag == "DefaultCloud")
                    {
                        cloud.tag = "Cumulonimbus";

                        // Turn 1x1 sprites into Cumulonimbus 
                        cloud.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = cloudScript.cloudParts[3];

                        cloudScript.cloudShadow.sprite = cloudScript.shadowArr[2];  // Update shadow
                    }

                    // Reset transform step and update UI regardless of previous cloud types
                    cloudScript.transformStep = 4;
                    cloudScript.UpdateTransformStepUI(cloudScript.transformStep);
                    cloudScript.inPool = true;
                }
                break;
            default:
                break;
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.gameObject.tag == "Pool")
        {
            cloudScript.transformStep = 4;
            cloudScript.UpdateTransformStepUI(cloudScript.transformStep);
            cloudScript.inPool = true;
        }
        switch (gameObject.tag)
        {
            case ("Sky_2x2"):
                if(other.gameObject.tag == "Steam"){
                if(cloudScript.isMoving==false){
                 cloudScript.Expand();
                 Destroy(other.gameObject);
                }
                }
                break;
            case("Sky_1x1"):
                if(other.gameObject.tag == "Steam"){
                if(cloudScript.isMoving==false){
                 cloudScript.Expand();
                 Destroy(other.gameObject);
                }
                }
                break;
            default:
                break;
            
        }

    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.tag == "Pool")
        {
            cloudScript.transformStep = 4;
            cloudScript.UpdateTransformStepUI(cloudScript.transformStep);
            cloudScript.justLeftPool = true;
        }
    }
}
