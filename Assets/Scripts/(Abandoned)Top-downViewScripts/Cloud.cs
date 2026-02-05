using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Cloud : MonoBehaviour
{
    #region Varibales

    [Header("Grid Trackers")]
    public int startScale = 3, currentScale, targetScale;
    [Space(5)]
    public int startGridIndex = 0, currentGridIndex;
    [Space(5)]
    public int startGridType, currentGridType, targetGridType;
    [Space(5)]
    public Transform startGrid, currentGrid, targetGrid;

    [Header("Cloud Parameters")]
    public bool isMoving;
    public float speed = 3;

    [Header("Shrink Tracker")]
    public bool isShrinking;
    public int shrinkStep = 3, currentShrinkStep;
    public TMPro.TextMeshProUGUI shrinkStepText;

    [Header("Shrink Parameters")]
    public int frame, increment, process;

    #endregion

    void Start()
    {
        // Initialize the size of the cloud
        transform.localScale = new Vector3(startScale, startScale, 1);

        // Initialize position to the starting grid
        transform.position = startGrid.position;

        if (startGrid.GetComponentInParent<Grids_1_3>() != null)
        {
            while (Grids_1_3.grids[startGridIndex] != startGrid)
            { startGridIndex++; }
            startGridType = 13;
        }
        else
        {
            while (Grids_2.grids[startGridIndex] != startGrid) 
            { startGridIndex++; }
            startGridType = 2;
        }

        currentScale = startScale; targetScale = currentScale;
        currentGridIndex = startGridIndex;
        currentGridType = startGridType; targetGridType = currentGridType;
        currentGrid = startGrid; targetGrid = currentGrid;

        isShrinking = false;
        currentShrinkStep = shrinkStep;
        shrinkStepText.text = currentShrinkStep.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        GetTargetGrid();
        MoveFinishCheck();

        // Chemical reaction check

        ShrinkCheck();  // If time to shrink: get tagret grid, target scale, and reset shrink step ui text or restart the level, also set up shrink parameters
        ShrinkFinishCheck();
    }

    private void FixedUpdate()
    {
        CloudMove();
        
        if (currentScale != targetScale)
        {
            CloudShrink();
            CloudMove();
        }
    }

    private void GetTargetGrid()
    {
        if (currentGrid != targetGrid) { return; }

        if (Input.GetKeyDown(KeyCode.W))
        {
            switch (transform.localScale.x)
            {
                case 3:
                    if (transform.position.y + 1 < Grids_1_3.verHighLimit)
                    {
                        targetGrid = Grids_1_3.grids[currentGridIndex - Grids_1_3.width];
                        currentGridIndex = currentGridIndex - Grids_1_3.width;
                    }
                    break;
                case 2:
                    if (transform.position.y < Grids_2.verHighLimit)
                    {
                        targetGrid = Grids_2.grids[currentGridIndex - Grids_2.width];
                        currentGridIndex = currentGridIndex - Grids_2.width;
                    }
                    break;
                case 1:
                    if (transform.position.y < Grids_1_3.verHighLimit)
                    {
                        targetGrid = Grids_1_3.grids[currentGridIndex - Grids_1_3.width];
                        currentGridIndex = currentGridIndex - Grids_1_3.width;
                    }
                    break;
                default:
                    break;
            }
        }
        else if (Input.GetKeyDown(KeyCode.A))
        {
            switch (transform.localScale.x)
            {
                case 3:
                    if (transform.position.x - 1 > Grids_1_3.horiLowLimit)
                    {
                        targetGrid = Grids_1_3.grids[--currentGridIndex];
                    }
                    break;
                case 2:
                    if (transform.position.x > Grids_2.horiLowLimit)
                    {
                        targetGrid = Grids_2.grids[--currentGridIndex];
                    }
                    break;
                case 1:
                    if (transform.position.x > Grids_1_3.horiLowLimit)
                    {
                        targetGrid = Grids_1_3.grids[--currentGridIndex];
                    }
                    break;
                default:
                    break;
            }
        }
        else if (Input.GetKeyDown(KeyCode.S))
        {
            switch (transform.localScale.x)
            {
                case 3:
                    if (transform.position.y - 1 > Grids_1_3.verLowLimit)
                    {
                        targetGrid = Grids_1_3.grids[currentGridIndex + Grids_1_3.width];
                        currentGridIndex = currentGridIndex + Grids_1_3.width;
                    }
                    break;
                case 2:
                    if (transform.position.y > Grids_2.verLowLimit)
                    {
                        targetGrid = Grids_2.grids[currentGridIndex - Grids_2.width];
                        currentGridIndex = currentGridIndex + Grids_2.width;
                    }
                    break;
                case 1:
                    if (transform.position.y > Grids_1_3.verLowLimit)
                    {
                        targetGrid = Grids_1_3.grids[currentGridIndex + Grids_1_3.width];
                        currentGridIndex = currentGridIndex + Grids_1_3.width;
                    }
                    break;
                default:
                    break;
            }
        }
        else if (Input.GetKeyDown(KeyCode.D))
        {
            switch (transform.localScale.x)
            {
                case 3:
                    if (transform.position.x + 1 < Grids_1_3.horiHighLimit)
                    {
                        targetGrid = Grids_1_3.grids[++currentGridIndex];
                    }
                    break;
                case 2:
                    if (transform.position.x < Grids_2.horiHighLimit)
                    {
                        targetGrid = Grids_2.grids[++currentGridIndex];
                    }
                    break;
                case 1:
                    if (transform.position.x < Grids_1_3.horiHighLimit)
                    {
                        targetGrid = Grids_1_3.grids[++currentGridIndex];
                    }
                    break;
                default:
                    break;
            }
        }
    }

    private void MoveFinishCheck()
    {
        if (Vector3.Distance(transform.position, targetGrid.position) <= 0.1 && currentGrid != targetGrid)
        {
            transform.position = targetGrid.position;   // Grid position synchronization
            currentGrid = targetGrid;   // Grid synchronization

            if (currentScale == targetScale)    // Update current shrink step is the cloud moves other than out of shrink
            { currentShrinkStep--; }

            shrinkStepText.text = currentShrinkStep.ToString();     // Update shrink step ui text

            if (currentGridType != targetGridType) { currentGridType = targetGridType; currentScale = targetScale; }    // Grid type syncrhnization
        }
    }

    private void CloudMove()
    {
        if (Vector3.Distance(transform.position, targetGrid.position) >= 0.1)
        {
            Vector3 dir = targetGrid.position - currentGrid.position;
            transform.Translate(dir.normalized * speed * Time.fixedDeltaTime, Space.World);
        }
    }

    private void ShrinkCheck()
    {
        if (currentShrinkStep == 0)
        {
            switch (currentScale)
            {
                case 3:
                    GridShift1322(3, 2);
                    currentShrinkStep = shrinkStep;
                    shrinkStepText.text = currentShrinkStep.ToString();
                    break;
                case 2:
                    GridShift2213(2, 1);
                    currentShrinkStep = shrinkStep;
                    shrinkStepText.text = currentShrinkStep.ToString();
                    break;
                case 1:
                    SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
                    break;
                default:
                    break;
            }
            ShrinkSetUp();
        }
    }

    private void GridShift2213(int from, int to)
    {
        switch(from, to)
        {
            case (2, 1):
                int temp = (currentGridIndex / Grids_2.width + 1) + (currentGridIndex % Grids_2.width + 1);
                targetGrid = Grids_1_3.grids[temp];
                targetScale = 1;
                break;
            case (2, 3):

                break;
            default:
                break;
        }
    }

    private void GridShift1322(int from, int to)
    {
        switch (from, to)
        {
            case (1, 2):

                break;
            case (3, 2):
                int temp = (currentGridIndex / Grids_1_3.width) * Grids_2.width + (currentGridIndex % Grids_1_3.width);
                targetGrid = Grids_2.grids[temp];
                targetScale = 2;
                break;
            default:
                break;
        }
    }

    private void ShrinkSetUp()
    {
        frame = (int)Mathf.Floor((transform.position - targetGrid.position).magnitude / (speed * Time.fixedDeltaTime));
        increment = 1 / frame;
        process = increment;
    }

    private void CloudShrink()
    {
        if (process < 1)
        {
            transform.localScale = new Vector3(Mathf.Lerp(currentScale, targetScale, process), Mathf.Lerp(currentScale, targetScale, process), 1);
            process += increment;
        }
    }

    private void ShrinkFinishCheck()
    {
        if (process >= 1)
        {
            // Finalize position and scale for rounding
            transform.position = targetGrid.position;
            transform.localPosition = new Vector3(targetScale, targetScale, 1);

            // Synchronize varibales
            currentGrid = targetGrid;
            currentScale = targetScale;

            // Reset shrink parameters
            frame = 0; increment = 0; process = 0;
        }
    }
}
