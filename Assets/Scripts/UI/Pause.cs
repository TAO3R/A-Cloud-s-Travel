using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pause : MonoBehaviour
{
    public GameObject PauseMenu;
    public void Pausegame(){
    
    PauseMenu.SetActive(true);
   }
   public void Resume(){
    
    PauseMenu.SetActive(false);
   }
}
