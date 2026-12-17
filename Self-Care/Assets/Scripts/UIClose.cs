using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Esc closes the topmost open thing first: notifications (-10) run before the pause popup (0) and the menu panel (10).
[DefaultExecutionOrder(-10)]
public class UIClose : MonoBehaviour
{
    static int escFrame = -1;

    // True once per Esc press; the first (topmost) handler to ask consumes it.
    public static bool TakeEsc()
    {
        if (!Input.GetKeyDown(KeyCode.Escape) || escFrame == Time.frameCount) return false;
        escFrame = Time.frameCount;
        return true;
    }

    void Update()
    {
        if (self.activeInHierarchy && TakeEsc()) terminateself();
    }

    public GameObject self;

    public void terminateself()
    {
        self.SetActive(false);

    }

}
