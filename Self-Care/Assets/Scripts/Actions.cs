using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Actions : MonoBehaviour
{
    public Happiness HappyBar;
    public Motivation MotiveBar;
    public Fatigue FatigueBar;
    public float FatigueDemeritHappy;
    public float FatigueDemeritMotive;
    public GameObject LoseNotification;
    public GameObject WinNotification;

    public GameObject AnimAction; // initialize game object to be editable from inspector (not necessarily important to fill in)
    public GameObject Character; // initialize original character into inspector

    // Runs before the first scene loads, whether or not any Actions object is active yet.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void InitFirstRun()
    {
        // First visit (fresh browser / PlayerPrefs): start a new game instead of an instant game over
        // with 0 happiness, 0 motivation and 0x multipliers.
        if (!PlayerPrefs.HasKey("HappyMultiplier"))
        {
            PlayerPrefs.SetFloat("Happiness", 25);
            PlayerPrefs.SetFloat("Motivation", 25);
            PlayerPrefs.SetFloat("Fatigue", 0);
            PlayerPrefs.SetFloat("money", 0);
            PlayerPrefs.SetFloat("HappyMultiplier", 1);
            PlayerPrefs.SetFloat("MotiveMultiplier", 1);
        }
    }

    void Start()
    {
        AnimAction.SetActive(false); // animation should not start, hence false
        Character.SetActive(true); // original character to appear at all times when idle, hence true
    }

    private void Update()
    {
        Lose();
    }

    // Called every frame and by some action buttons in the scene (they referenced a Lose() that no longer existed).
    public void Lose()
    {
        if ((PlayerPrefs.GetFloat("Happiness")) <= 0 && (PlayerPrefs.GetFloat("Motivation")) <= 0)
        {
            LoseNotification.SetActive(true);
        }
    }

    public void ButtonPress()
    {
        // on button press, the character would play the action selected
        AnimAction.SetActive(true);
        Character.SetActive(false); // hide the original character model
        Invoke("EndAnimation", 5f); // invoke animation, play for 5 seconds
            
    }

    void EndAnimation()
    {
        // after 5 seconds, the animation would end and the original chracter model would show
        AnimAction.SetActive(false);
        Character.SetActive(true);
    }

    // Adds delta (gains scaled by the multiplier bought in the shop) to a stat and clamps it to 0..100.
    // The old code multiplied the whole stat by the multiplier and clamped before multiplying,
    // so with a 2x multiplier the bar doubled on every action and could pass 100.
    float AddStat(string key, float delta, float multiplier)
    {
        if (delta > 0) delta *= multiplier;
        float value = Mathf.Clamp(PlayerPrefs.GetFloat(key) + delta, 0, 100);
        PlayerPrefs.SetFloat(key, value);
        return value;
    }

    //adds happiness points based on what is put in the inspector
    public void ModifyHappiness(float happiness)
    {
        HappyBar.SetHappy(AddStat("Happiness", happiness, PlayerPrefs.GetFloat("HappyMultiplier", 1)));
    }

    //adds motivation points based on what is put in the inspector
    public void ModifyMotivation(float motivation)
    {
        MotiveBar.SetMotivation(AddStat("Motivation", motivation, PlayerPrefs.GetFloat("MotiveMultiplier", 1)));
    }

    public void ModifyFatigue(float fatigue)
    {
        FatigueBar.SetFatigue(AddStat("Fatigue", fatigue, 1));
    }

    //code to reset entire motivation value to 25 
    public void ResetMotivation(float motivation)
    {
        PlayerPrefs.SetFloat("Motivation", 25);
        MotiveBar.SetMotivation(PlayerPrefs.GetFloat("Motivation"));
    }

    //code to reset entire happiness value to 25 
    public void ResetHappiness(float happiness)
    {
        PlayerPrefs.SetFloat("Happiness", 25);
        HappyBar.SetHappy(PlayerPrefs.GetFloat("Happiness"));
    }

    //motivation mulitplier
    public void MotiveMultiplier(float motive)
    {
        PlayerPrefs.SetFloat("MotiveMultiplier", (PlayerPrefs.GetFloat("MotiveMultiplier") + motive));
    }

    //happiness multiplier
    public void HappyMultiplier(float motive)
    {
        PlayerPrefs.SetFloat("HappyMultiplier", (PlayerPrefs.GetFloat("HappyMultiplier") + motive));
    }

    //reset motivation
    public void ResetMotiveMultiplier(float motive)
    {
        PlayerPrefs.SetFloat("MotiveMultiplier", 1);
    }

    //reset happiness
    public void ResetHappyMultiplier(float motive)
    {
        PlayerPrefs.SetFloat("HappyMultiplier", 1);
    }

    public void FatigueDemerit(float fatigueMin)
    {
        if ((PlayerPrefs.GetFloat("Fatigue")) > fatigueMin)
        {
            // Unscaled by the shop multipliers (as before), just clamped.
            HappyBar.SetHappy(AddStat("Happiness", -FatigueDemeritHappy, 1));
            MotiveBar.SetMotivation(AddStat("Motivation", -FatigueDemeritMotive, 1));
        }
    }
}
