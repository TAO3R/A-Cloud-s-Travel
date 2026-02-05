using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class IsometricCloudMove : MonoBehaviour
{
    #region Variables

    [Header("Cloud Move Related")]
    [Tooltip("Speed at which the cloud moves")]
    public float speed;
    [Tooltip("Boolean that indicates whether the cloud should be moving")]
    public bool isMoving, isBlownByWind;

    public Vector3 targetPos, windBlownPos;

    [Header("Cloud Shrink/Expand Related")]
    public int currentScale, targetScale, shrinkStep;
    public bool getSteam;
    public TMPro.TextMeshProUGUI shrinkText;
    [Space(10)]
    public Sprite[] cloudParts;
    public Sprite[] shadowArr;
    public SpriteRenderer cloudShadow;

    [Header("Cloud Type Related")]
    public int transformStep;
    public string moveInitType;
    public bool inPool;     // Used to indicate whether the cloud is in pool or travelled through a pool during its last move
    public bool justLeftPool;   // Used to distinguish whether the cloud left pool out of moving or shrinking
    public TMPro.TextMeshProUGUI transformText;

    [Header("Collider")]
    public PolygonCollider2D[] colliderArr;

    #endregion
    private Animator anim;
    public AudioSource Expandsound;
    public AudioSource shrinksound;
    public AudioSource Movesound;
    public AudioSource Disappearsound;
    

    void Start()
    {
        // Initialize cloud move parameters
        speed = 3;
        isMoving = false;
        isBlownByWind = false;
        targetPos = transform.position;
        windBlownPos = new Vector3(0, 0, 233);

        // Initialize cloud shrink parameters
        currentScale = 3;
        targetScale = currentScale;
        getSteam = false;
        shrinkStep = 3;
        UpdateShrinkStepUI(shrinkStep);

        // Initiate cloud type
        transformStep = 4;
        moveInitType = gameObject.tag;
        inPool = false;
        justLeftPool = false;
        UpdateTransformStepUI(transformStep);

        // Initialize cloud collider parent and enable collider corresponding to current scale
        colliderArr = new PolygonCollider2D[transform.Find("ColliderParent").childCount];
        for(int i = 0; i < colliderArr.Length; i++)
        {
            colliderArr[i] = transform.Find("ColliderParent").GetChild(i).GetComponent<PolygonCollider2D>();
        }
        SelectCollider();

        anim = gameObject.GetComponent<Animator>();
    }

    void Update()
    {
        if (!isMoving && !isBlownByWind)
        {   
            CloudMoveAttempt();
            CloudMoveAttemptCheck();
        }

        if (isMoving)
        { CloudMoveFinishCheck(); }

        if (!isMoving)
        {
            TransformCheck();
            ShrinkCheck();
            WindBlownCheck();
        }

        if (isBlownByWind)
        {
            WindBlownFinishCheck();
        }
    }

   void FixedUpdate()
    {
        if (isMoving)
        {
            CloudMove();
        }
        if (!isMoving && isBlownByWind)
        {
            BlownByWind();
        }
    }

    public void CloudMoveAttempt()  // Get target pos of moving
    {
        if (Input.GetKeyDown(KeyCode.W))
        {   Movesound.Play();
            switch (currentScale)
            {
                case 3:
                    targetPos = new Vector3(targetPos.x + 1.5f, targetPos.y + 0.75f, targetPos.z);
                    break;
                case 2:
                    targetPos = new Vector3(targetPos.x + 1f, targetPos.y + 0.5f, targetPos.z);
                    break;
                case 1:
                    targetPos = new Vector3(targetPos.x + 0.5f, targetPos.y + 0.25f, targetPos.z);
                    break;
                default:
                    Debug.Log("��ô�����أ�");
                    break;
            }
           
        }
        else if (Input.GetKeyDown(KeyCode.A))
        {   Movesound.Play();
            switch (currentScale)
            {   
                case 3:
                    targetPos = new Vector3(targetPos.x - 1.5f, targetPos.y + 0.75f, targetPos.z);
                    break;
                case 2:
                    targetPos = new Vector3(targetPos.x - 1f, targetPos.y + 0.5f, targetPos.z);
                    break;
                case 1:
                    targetPos = new Vector3(targetPos.x - 0.5f, targetPos.y + 0.25f, targetPos.z);
                    break;
                default:
                    Debug.Log("��ô�����أ�");
                    break;
            }
            
        }
        else if (Input.GetKeyDown(KeyCode.S))
        {   Movesound.Play();
            switch (currentScale)
            {
                case 3:
                    targetPos = new Vector3(targetPos.x - 1.5f, targetPos.y - 0.75f, targetPos.z);
                    break;
                case 2:
                    targetPos = new Vector3(targetPos.x - 1f, targetPos.y - 0.5f, targetPos.z);
                    break;
                case 1:
                    targetPos = new Vector3(targetPos.x - 0.5f, targetPos.y - 0.25f, targetPos.z);
                    break;
                default:
                    Debug.Log("��ô�����أ�");
                    break;
            }
            
        }
        else if (Input.GetKeyDown(KeyCode.D))
        {    Movesound.Play();
            switch (currentScale)
            {
                
                case 3:
                    targetPos = new Vector3(targetPos.x + 1.5f, targetPos.y - 0.75f, targetPos.z);
                    break;
                case 2:
                    targetPos = new Vector3(targetPos.x + 1f, targetPos.y - 0.5f, targetPos.z);
                    break;
                case 1:
                    targetPos = new Vector3(targetPos.x + 0.5f, targetPos.y - 0.25f, targetPos.z);
                    break;
                default:
                    Debug.Log("��ô�����أ�");
                    break;
            }
            
        }
    }

    public void CloudMoveAttemptCheck()
    {
        if (transform.position != targetPos)
        {
            isMoving = true;
        }
        if (justLeftPool)   // In case the cloud left the pool out of shrinking; Booleans need to be reset to reduce transformStep by one after this move
        {
            justLeftPool = false;
            inPool = false;
        }
    }

    public void CloudMove()
    {
        Vector3 dir = (targetPos - transform.position).normalized;
        transform.Translate(dir * speed * Time.fixedDeltaTime);
    }

    public void CloudMoveFinishCheck()
    {
        if ((transform.position - targetPos).magnitude < (speed * Time.fixedDeltaTime + 0.01))
        {
            // Position Synchronization
            transform.position = targetPos;
            isMoving = false;

            // Decrement shrink step by one and update UI, only if the cloud did not expand during the last move
            if (getSteam)
            { getSteam = false; }
            else { UpdateShrinkStepUI(--shrinkStep); }

            // Decrement transform step by one and update UI if the cloud is not of default type
            if (gameObject.tag != "DefaultCloud")
            {   
                if (moveInitType != gameObject.tag)     
                { moveInitType = gameObject.tag; }      // The type transformation happened during the last move, so no step reduction is needed
                else if (inPool)
                { inPool = false; }
                else
                { UpdateTransformStepUI(--transformStep); }     // If the transformation from default to a special didn't happen during the last move
            }
        }
    }

    public void TransformCheck()    // Checks if the cloud need to transform back to default type
    {
        if (transformStep == 0)
        {
            transformStep = 4;
            UpdateTransformStepUI(transformStep);
            gameObject.tag = "DefaultCloud";
            CloudTransform();
        }
    }

    public void CloudTransform()    // Changes cloud appearance to default according to its current scale
    {
        switch (currentScale)
        {
            case 3:
                transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = cloudParts[0];
                for (int i = 1; i <= 7; i++)
                {
                    transform.GetChild(i).GetComponent<SpriteRenderer>().sprite = cloudParts[1];
                }
                transform.GetChild(8).GetComponent<SpriteRenderer>().sprite = cloudParts[2];
                cloudShadow.sprite = shadowArr[0];  // Update shadow
                break;
            case 2:
                transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = cloudParts[0];
                transform.GetChild(1).GetComponent<SpriteRenderer>().sprite = cloudParts[1];
                transform.GetChild(3).GetComponent<SpriteRenderer>().sprite = cloudParts[1];
                transform.GetChild(4).GetComponent<SpriteRenderer>().sprite = cloudParts[2];
                cloudShadow.sprite = shadowArr[1];  // Update shadow
                break;
            case 1:
                transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = cloudParts[0];
                cloudShadow.sprite = shadowArr[2];  // Update shadow
                break;
            default:
                break;
        }
    }

    public void ShrinkCheck()
    {
        if (shrinkStep == 0)
        {
            shrinkStep = 3;
            UpdateShrinkStepUI(shrinkStep);   // Reset shrink step and UI

            targetScale--;
            Shrink();
            shrinksound.Play();
        }
    }

    public void Shrink()
    {
        switch(currentScale, targetScale)
        {
            case (3, 2):
                switch (gameObject.tag)
                {
                    case "DefaultCloud":
                        transform.GetChild(4).GetComponent<SpriteRenderer>().sprite = cloudParts[2];    // The middle becomes the tail
                        cloudShadow.sprite = shadowArr[1];  // Update shadow
                        break;
                    case "Cumulonimbus":
                        transform.GetChild(4).GetComponent<SpriteRenderer>().sprite = cloudParts[5];    // The middle becomes the tail
                        cloudShadow.sprite = shadowArr[1];  // Update shadow
                        break;
                    case "ThunderCloud":
                        transform.GetChild(4).GetComponent<SpriteRenderer>().sprite = cloudParts[8];    // The middle becomes the tail
                        cloudShadow.sprite = shadowArr[4];  // Update shadow
                        break;
                    case "ThunderStorm":
                        transform.GetChild(4).GetComponent<SpriteRenderer>().sprite = cloudParts[11];    // The middle becomes the tail
                        cloudShadow.sprite = shadowArr[7];  // Update shadow
                        break;
                    default:
                        break;
                }
                currentScale = targetScale;     // Update the recorded scale
                SelectCollider();   // Update collider
                Debug.Log("Cloud shrinks from 3 ~ 2");
                anim.Play("Cloud_Shrink3to2");
                break;

            case (2, 1):
                switch (gameObject.tag)
                {
                    case "DefaultCloud":
                        cloudShadow.sprite = shadowArr[2];  
                        break;
                    case "Cumulonimbus":
                        cloudShadow.sprite = shadowArr[2];
                        break;
                    case "ThunderCloud":
                        cloudShadow.sprite = shadowArr[4];
                        break;
                    case "ThunderStorm":
                        cloudShadow.sprite = shadowArr[8];
                        break;
                    default:
                        break;
                }   // Update shadow
                currentScale = targetScale;     // Update the recorded scale
                SelectCollider();   // Update collider
                Debug.Log("Cloud shrinks from 2 ~ 1");
                anim.Play("Cloud_Shrink2to1");
                break;
            case (1, 0):
                anim.Play("Cloud_Disappear");
                break;
            default:
                Debug.Log("��ô�����أ�");
                break;
        }
    }

    public void Shrink_3_to_2()
    {
        transform.GetChild(2).GetComponent<SpriteRenderer>().sprite = null;
        transform.GetChild(5).GetComponent<SpriteRenderer>().sprite = null;
        transform.GetChild(6).GetComponent<SpriteRenderer>().sprite = null;
        transform.GetChild(7).GetComponent<SpriteRenderer>().sprite = null;
        transform.GetChild(8).GetComponent<SpriteRenderer>().sprite = null;
    }

    public void Shrink_2_to_1()
    {
        transform.GetChild(1).GetComponent<SpriteRenderer>().sprite = null;
        transform.GetChild(3).GetComponent<SpriteRenderer>().sprite = null;
        transform.GetChild(4).GetComponent<SpriteRenderer>().sprite = null;
    }

    public void Disappear()
    {
        Invoke(nameof(CloudDissipate), 1f);
        Disappearsound.Play();
    }

    public void Expand()
    {
        switch (currentScale, targetScale)
        {
            case (1, 2):
                switch (gameObject.tag)
                {
                    case "DefaultCloud":
                        transform.GetChild(1).GetComponent<SpriteRenderer>().sprite = cloudParts[1];
                        transform.GetChild(3).GetComponent<SpriteRenderer>().sprite = cloudParts[1];
                        transform.GetChild(4).GetComponent<SpriteRenderer>().sprite = cloudParts[2];
                        cloudShadow.sprite = shadowArr[1];  // Update shadow
                        break;
                    case "Cumulonimbus":
                        transform.GetChild(1).GetComponent<SpriteRenderer>().sprite = cloudParts[4];
                        transform.GetChild(3).GetComponent<SpriteRenderer>().sprite = cloudParts[4];
                        transform.GetChild(4).GetComponent<SpriteRenderer>().sprite = cloudParts[5];
                        cloudShadow.sprite = shadowArr[1];  // Update shadow
                        break;
                    case "ThunderCloud":
                        transform.GetChild(1).GetComponent<SpriteRenderer>().sprite = cloudParts[7];
                        transform.GetChild(3).GetComponent<SpriteRenderer>().sprite = cloudParts[7];
                        transform.GetChild(4).GetComponent<SpriteRenderer>().sprite = cloudParts[8];
                        cloudShadow.sprite = shadowArr[4];  // Update shadow
                        break;
                    case "ThunderStorm":
                        transform.GetChild(1).GetComponent<SpriteRenderer>().sprite = cloudParts[10];
                        transform.GetChild(3).GetComponent<SpriteRenderer>().sprite = cloudParts[10];
                        transform.GetChild(4).GetComponent<SpriteRenderer>().sprite = cloudParts[11];
                        cloudShadow.sprite = shadowArr[7];  // Update shadow
                        break;
                }
                currentScale = targetScale;     // Update recorded scale
                anim.Play("DefaultCloud_Expand");
                SelectCollider();   // Update collider
                Debug.Log("Cloud expands from 1 ~ 2");
                Expandsound.Play();
                break;
            case (2, 3):
                switch (gameObject.tag)
                {
                    case "DefaultCloud":
                        transform.GetChild(4).GetComponent<SpriteRenderer>().sprite = cloudParts[1];    // The middle becomes the body
                        transform.GetChild(2).GetComponent<SpriteRenderer>().sprite = cloudParts[1];
                        transform.GetChild(5).GetComponent<SpriteRenderer>().sprite = cloudParts[1];
                        transform.GetChild(6).GetComponent<SpriteRenderer>().sprite = cloudParts[1];
                        transform.GetChild(7).GetComponent<SpriteRenderer>().sprite = cloudParts[1];
                        transform.GetChild(8).GetComponent<SpriteRenderer>().sprite = cloudParts[2];
                        cloudShadow.sprite = shadowArr[0];  // Update shadow
                        break;
                    case "Cumulonimbus":
                        transform.GetChild(4).GetComponent<SpriteRenderer>().sprite = cloudParts[4];    // The middle becomes the body
                        transform.GetChild(2).GetComponent<SpriteRenderer>().sprite = cloudParts[4];
                        transform.GetChild(5).GetComponent<SpriteRenderer>().sprite = cloudParts[4];
                        transform.GetChild(6).GetComponent<SpriteRenderer>().sprite = cloudParts[4];
                        transform.GetChild(7).GetComponent<SpriteRenderer>().sprite = cloudParts[4];
                        transform.GetChild(8).GetComponent<SpriteRenderer>().sprite = cloudParts[5];
                        cloudShadow.sprite = shadowArr[0];  // Update shadow
                        break;
                    case "ThunderCloud":
                        transform.GetChild(4).GetComponent<SpriteRenderer>().sprite = cloudParts[7];    // The middle becomes the body
                        transform.GetChild(2).GetComponent<SpriteRenderer>().sprite = cloudParts[7];
                        transform.GetChild(5).GetComponent<SpriteRenderer>().sprite = cloudParts[7];
                        transform.GetChild(6).GetComponent<SpriteRenderer>().sprite = cloudParts[7];
                        transform.GetChild(7).GetComponent<SpriteRenderer>().sprite = cloudParts[7];
                        transform.GetChild(8).GetComponent<SpriteRenderer>().sprite = cloudParts[8];
                        cloudShadow.sprite = shadowArr[3];  // Update shadow
                        break;
                    case "ThunderStorm":
                        transform.GetChild(4).GetComponent<SpriteRenderer>().sprite = cloudParts[10];    // The middle becomes the body
                        transform.GetChild(2).GetComponent<SpriteRenderer>().sprite = cloudParts[10];
                        transform.GetChild(5).GetComponent<SpriteRenderer>().sprite = cloudParts[10];
                        transform.GetChild(6).GetComponent<SpriteRenderer>().sprite = cloudParts[10];
                        transform.GetChild(7).GetComponent<SpriteRenderer>().sprite = cloudParts[10];
                        transform.GetChild(8).GetComponent<SpriteRenderer>().sprite = cloudParts[11];
                        cloudShadow.sprite = shadowArr[6];  // Update shadow
                        break;
                }   
                currentScale = targetScale;     // Update recorded scale
                anim.Play("DefaultCloud_Expand");
                SelectCollider();   // Update collider
                Debug.Log("Cloud expands from 2 ~ 3");
                Expandsound.Play();
                break;
            default:
                Debug.Log("��ô�����أ�");
                break;
        }
        getSteam = true;
    }


    public void ClearCollider()     // Disable all colliders
    {
        foreach(PolygonCollider2D cld in colliderArr)
        {
            cld.enabled = false;
        }
    }

    public void SelectCollider()    // Disable all colliders first then activate colliders according to recorded current scale
    {
        ClearCollider();
        switch (currentScale)
        {
            case 3:
                colliderArr[0].enabled = true;
                colliderArr[3].enabled = true;
                break;
            case 2:
                colliderArr[1].enabled = true;
                colliderArr[4].enabled = true;
                break;
            case 1:
                colliderArr[2].enabled = true;
                colliderArr[5].enabled = true;
                break;
            default:
                break;
        }
    }

    public void UpdateShrinkStepUI(int _i)
    {
        shrinkText.text =  _i.ToString() ;
    }

    public void UpdateTransformStepUI(int _i)
    {
        transformText.text =  _i.ToString() ;
    }

    public void WindBlownCheck()
    {
        if (windBlownPos != new Vector3(0, 0, 233))
        {
            isBlownByWind = true;
        }
    }

    public void WindBlownFinishCheck()
    {
        if ((transform.position - windBlownPos).magnitude <= (speed * Time.fixedDeltaTime + 0.01))
        {
            // Position synchronization
            transform.position = windBlownPos;
            targetPos = windBlownPos;

            // Reset wind blown parameters
            isBlownByWind = false;
            windBlownPos = new Vector3(0, 0, 233);
        }
    }

    public void BlownByWind()
    {
        Vector3 dir = (windBlownPos - transform.position).normalized;
        transform.Translate(dir * speed * Time.fixedDeltaTime);
    }

    public void CloudDissipate()
    {
        // Select the dissipate animation that corresponds to could type - gameobject.tag

        // Put the next line at the end of the dissipate animation
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }   // Manages what happens when the cloud shrinks to zero (annimation, restart level)

}
