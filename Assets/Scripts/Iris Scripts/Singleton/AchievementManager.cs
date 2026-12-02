using TMPro;
using DLLTimer;
using UnityEngine;
using System.Collections.Generic;

public class AchievementManager : Singleton<AchievementManager>
{
    TextMeshProUGUI achieveText;
    string bufferedText = "";
    Timer timer = new Timer();
    List<string> remainingAchievements = new List<string>();

    int shotsFired;

    private void Start()
    {
        InitializeAchieves();
        timer.TimesUp += TextVanish;
        OrbCollision.LevelOver += CheckTimerChallenge;
        BulletSpawner.BulletShot += ShotFired;
    }

    void InitializeAchieves()
    {
        remainingAchievements.Add("Bronze Medalist");
        remainingAchievements.Add("Silver Medalist");
        remainingAchievements.Add("Gold Medalist");
        remainingAchievements.Add("Massacre");
        remainingAchievements.Add("Genocide");
        remainingAchievements.Add("Trigger Happy");
        remainingAchievements.Add("All-Powerful");
    }

    void OnLevelWasLoaded()
    {
        shotsFired = 0;
        RenderAchievements();
    }

    void CheckTimerChallenge()
    {
        float timeLeft = Object.FindFirstObjectByType<GameManager>().timeRemaining;
        if (timeLeft >= 100)
        {
            AddBufferedAchievement("Gold Medalist");
        }
        if (timeLeft >= 90)
        {
            AddBufferedAchievement("Silver Medalist");
        }
        if (timeLeft >= 80)
        {
            AddBufferedAchievement("Bronze Medalist");
        }
    }

    void ShotFired()
    {
        shotsFired++;
        if (shotsFired >= 9)
        {
            AddBufferedAchievement("Trigger Happy");
        }
    }

    void AddBufferedAchievement(string achieveName)
    {
        if (remainingAchievements.Contains(achieveName))
        {
            bufferedText = bufferedText + "\n" + achieveName;
            remainingAchievements.Remove(achieveName);
            RenderAchievements();
        }
    }

    void RenderAchievements()
    {
        achieveText = GameObject.Find("Achievements").GetComponent<TextMeshProUGUI>();
        achieveText.text = bufferedText;
        timer.StartTimer(5.0f);
    }

    void TextVanish()
    {
        achieveText.text = "";
        bufferedText = "";
    }

    void Update()
    {
        if (timer.timeLeft > 0)
        {
            timer.ReduceTimer(Time.deltaTime);
        }
    }
}
