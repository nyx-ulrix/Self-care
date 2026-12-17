using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class coolDown : MonoBehaviour
{
    public Button mainRoutine;
    public Button sideRoutine1;
    public Button sideRoutine2;
    public float cooldownTimeMain = 2f;

    IEnumerator Delay()
    {
        yield return new WaitForSeconds(cooldownTimeMain);
        mainRoutine.interactable = true;
        sideRoutine1.interactable = true;
        sideRoutine2.interactable = true;
        coolingDown = false;
    }
    bool coolingDown;
    // Listener added once; the old Update() added a new listener and started a new coroutine every frame while the buttons were disabled.
    void Start()
    {
        mainRoutine.onClick.AddListener(buttonClicked);
    }

    void Update()
    {
        if (!coolingDown && !mainRoutine.interactable && !sideRoutine1.interactable && !sideRoutine2.interactable)
        {
            coolingDown = true;
            StartCoroutine(Delay());
        }
    }

    void buttonClicked()
    {
        mainRoutine.interactable = false;
        sideRoutine1.interactable = false;
        sideRoutine2.interactable = false;
    }

}
