using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class Mainmenu : MonoBehaviour
{  
    public GameObject defaultpanel;
    public int Scenes;
   
   public void Play(){
       SceneManager.LoadScene(1);
       Scenes=1;
       
   }
   public void Quitgame(){
       Application.Quit();
   }
   
   public void BackToMainMenu(){
       SceneManager.LoadScene(0);
       Scenes=0;
   }
   public void Levelselect(){
       SceneManager.LoadScene(6);
       Scenes=6;
    
   }
  }

