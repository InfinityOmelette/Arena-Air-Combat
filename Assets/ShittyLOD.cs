using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShittyLOD : MonoBehaviour
{


    public GameObject hull;
    public GameObject detail;
    public GameObject rails;
    public GameObject nets;
    public GameObject dish;


    

    public float farDist;
    public float veryFarDist;

    public float refreshTime = .65f;
    private float refreshTimer;

    public float currentDistDebug;

    public bool showAllOverride = false;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!showAllOverride)
        {
            refreshTimerProcess();
        }
        
    }

    void refreshTimerProcess()
    {
        if (refreshTimer < 0f)
        {
            refreshTimer = refreshTime;
            checkDist();
        }
        else
        {
            refreshTimer -= Time.deltaTime;
        }
    }

    // i know this fuckin sucks but i cba
    public void checkDist()
    {
        Camera main = Camera.main;
        if(main != null)
        {
            float dist = Vector3.Distance(transform.position, main.transform.position);

            currentDistDebug = dist;

            if(dist < farDist)
            {
                setObjShow(hull, true);
                setObjShow(rails, true);
                setObjShow(nets, true);
                setObjShow(dish, true);
                setObjShow(detail, true);
            }
            else if(dist < veryFarDist)
            {
                setObjShow(nets, false);
                setObjShow(rails, false);

                setObjShow(hull, true);
                setObjShow(dish, true);
                setObjShow(detail, true);


            }
            else
            {
                setObjShow(nets, false);
                setObjShow(rails, false);
                setObjShow(detail, false);


                setObjShow(hull, true);
                setObjShow(dish, true);
            }


        }
    }




    public void setObjShow(GameObject obj, bool doShow)
    {
        bool current = obj.activeSelf;
        if(current != doShow)
        {
            obj.SetActive(doShow);
        }
    }
}
