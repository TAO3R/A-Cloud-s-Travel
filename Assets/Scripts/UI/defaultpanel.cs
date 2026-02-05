using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;



public class defaultpanel : MonoBehaviour
{
     public Button Start,LevelSelect,quit,Default;
     public GameObject defaultpanel1;
     public void DefaultPanel(){
       defaultpanel1.SetActive(true);
       Start.interactable=false;
       LevelSelect.interactable=false;
       quit.interactable=false;
       Default.interactable=false;
   }
     public void CancelDefaultPanel(){
       defaultpanel1.SetActive(false);
       Start.interactable=true;
       LevelSelect.interactable=true;
       quit.interactable=true;
       Default.interactable=true;
       SceneManager.LoadScene(0);
   }
}

