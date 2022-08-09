using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class  Notes : MonoBehaviour
{
    public float beatTempo;
    public bool hasStarted;
    public NoteType noteType;
    void Start()
    {
        beatTempo = beatTempo / 60f;
    }

    void Update()
    {
        if (!hasStarted){
            if (Input.anyKeyDown){ 
                hasStarted = true;
            }
        } else{
            RectTransform.position += new Vector3(0, beatTempo * Time.deltaTime, 0);
        }
    }
}
