using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class  Notes : MonoBehaviour
{
    public float beatTempo;
    public bool hasStarted;
    public RhythmController.NoteType noteType;
    public RectTransform note;
    public float timeElapsed = 0;
    void Start()
    {
        beatTempo = beatTempo;
    }

    void Update()
    {
        if (!hasStarted || timeElapsed >= 60){
            if (Input.anyKeyDown){ 
                hasStarted = true;
            }
        } else{
            timeElapsed += Time.deltaTime;
            note.position += new Vector3(0, beatTempo * Time.deltaTime, 0);
        }
    }
}
