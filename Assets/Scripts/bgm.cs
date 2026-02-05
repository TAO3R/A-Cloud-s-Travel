using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bgm : MonoBehaviour
{
    // Start is called before the first frame update
    private GameObject instance=null;
    public GameObject bgmprefab;
    private void Awake(){
        instance=GameObject.FindGameObjectWithTag("sounds");
       if(instance==null){
          instance = (GameObject)Instantiate(bgmprefab);  
    }
    DontDestroyOnLoad(instance);
}
}
