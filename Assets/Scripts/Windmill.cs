using UnityEditor;
using UnityEngine;

public class Windmill : MonoBehaviour
{
    public Sprite brokenWindmill;

    private GameObject[] windField;

    private void Start()
    {
        windField = new GameObject[transform.childCount];

        for (int i = 0; i < windField.Length; i++)
        {
            windField[i] = transform.GetChild(i).gameObject;
        }
    }

    public void WindmillCollapse()
    {
        for (int i = 0; i < windField.Length; i++)
        {
            windField[i].SetActive(false);
        }
        gameObject.GetComponent<SpriteRenderer>().sprite = brokenWindmill;
        gameObject.tag = "BrokenWindmill";
    }
}
