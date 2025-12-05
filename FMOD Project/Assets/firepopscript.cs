using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity;

public class firepopscript : MonoBehaviour
{
    public bool shouldPop = false;

    void Start()
    {
        Firepops = RuntimeManager.CreateInstance("event:/Firepops");
        Firepops.set3DAttributes(FMODUnity.RuntimeUtils.To3DAttributes(gameObject));
    }



    private FMOD.Studio.EventInstance Firepops;
    // Start is called before the first frame update
    void OnTriggerEnter(Collider other)
    {
        StartCoroutine(FireCrackle());
        shouldPop = true;
    }

    void OnTriggerExit(Collider other)
    {
        shouldPop = false;
    }

    IEnumerator FireCrackle()
    {
        do
        {
            yield return new WaitForSeconds(2);
            Firepops.start();

            yield return new WaitForSeconds(2);
            Firepops.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);


           
        } while (shouldPop == true);

    }

   
}

