using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Fishing : MonoBehaviour
{
    public float fishingProgress;
    public float difficulty;
    public RectTransform fishingProgressBar;

    // Update is called once per frame
    void Update()
    {
        fishingProgress = Mathf.Clamp(fishingProgress - Time.deltaTime * difficulty, 0, 100);
        if (Input.GetKeyDown("space")){
            fishingProgress = Mathf.Clamp(fishingProgress + 1, 0, 100);
        }
        fishingProgressBar.anchorMax = new Vector2(fishingProgress / 100, 1);
        print(fishingProgressBar.anchoredPosition);
    }
}
