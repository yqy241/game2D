using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms;

public class ChangeUI : MonoBehaviour
{
    public CanvasGroup canvas;
    private bool skilltreeopen = false;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            if (skilltreeopen)
            {
                Time.timeScale = 1;
                canvas.alpha = 0;
                canvas.blocksRaycasts = false;
                skilltreeopen = false;
            }
            else
            {
                Time.timeScale = 0;
                canvas.alpha = 1;
                canvas.blocksRaycasts = true;
                skilltreeopen = true;
            }
        }
    }
}
