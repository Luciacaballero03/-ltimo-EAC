using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectManager : MonoBehaviour
{
    public NoCubo [] capsula;
    // Start is called before the first frame update
    void Start()
    {
        capsula = FindObjectsOfType<NoCubo>();

        for (int i = 0; i < capsula.Length; i++){
             capsula[i].entera = Random.Range (1,10);
        }

        for (int i = 0; i < capsula.Length; i++){
             capsula[i].rotationSpeed = Random.Range (1,4);
        }

        for (int i = 0; i < capsula.Length; i++){
            if (capsula[i].entera < 5){
                capsula[i].rotationSpeed = 0;
            }
        } 
    }
}
