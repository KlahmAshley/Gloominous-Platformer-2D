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
    SceneChanger sceneMan;

    int shotsFired;
    int timesDied;
    int enemiesKilledInLevel;

    private void Start()
    {
        InitializeAchieves();
        sceneMan = GameObject.FindFirstObjectByType<SceneChanger>();
        timer.TimesUp += TextVanish;
        SceneChanger.PlayerDied += PlayerDeath;
        OrbCollision.LevelOver += CheckTimerChallenge;
        BulletSpawner.BulletShot += ShotFired;
        Enemy.Death += EnemyKilled;
    }

    void InitializeAchieves()
    {
        remainingAchievements.Add("Bronze Medalist 1");
        remainingAchievements.Add("Silver Medalist 1");
        remainingAchievements.Add("Gold Medalist 1");
        remainingAchievements.Add("Bronze Medalist 2");
        remainingAchievements.Add("Silver Medalist 2");
        remainingAchievements.Add("Gold Medalist 2");
        remainingAchievements.Add("Bronze Medalist 3");
        remainingAchievements.Add("Silver Medalist 3");
        remainingAchievements.Add("Gold Medalist 3");
        remainingAchievements.Add("Massacre");
        remainingAchievements.Add("Genocide");
        remainingAchievements.Add("Trigger Happy");
        remainingAchievements.Add("All-Powerful");
        remainingAchievements.Add("More Than 9 Lives");
        remainingAchievements.Add("Perfect!");
    }

    void OnLevelWasLoaded()
    {
        shotsFired = 0;
        RenderAchievements();
    }

    void CheckTimerChallenge()
    {
        float timeLeft = Object.FindFirstObjectByType<GameManager>().timeRemaining;
        if (sceneMan.current_level == 1)
        {
            if (timeLeft >= 100)
            {
                AddBufferedAchievement("Gold Medalist 1");
            }
            if (timeLeft >= 85)
            {
                AddBufferedAchievement("Silver Medalist 1");
            }
            if (timeLeft >= 70)
            {
                AddBufferedAchievement("Bronze Medalist 1");
            }
        }
        else if (sceneMan.current_level == 1)
        {
            if (timeLeft >= 100)
            {
                AddBufferedAchievement("Gold Medalist 2");
            }
            if (timeLeft >= 85)
            {
                AddBufferedAchievement("Silver Medalist 2");
            }
            if (timeLeft >= 70)
            {
                AddBufferedAchievement("Bronze Medalist 2");
            }
        }
    }

    void PlayerDeath()
    {
        timesDied++;
        enemiesKilledInLevel = 0;
        if (timesDied >= 10)
        {
            AddBufferedAchievement("More Than 9 Lives");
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

    void EnemyKilled()
    {
        enemiesKilledInLevel++;
        print(enemiesKilledInLevel);
        if (sceneMan.current_level == 1 && enemiesKilledInLevel >= 6)
        {
            AddBufferedAchievement("Massacre");
        }
        else if (sceneMan.current_level == 2 && enemiesKilledInLevel >= 9)
        {
            AddBufferedAchievement("Massacre");
        }
    }

    void AddBufferedAchievement(string achieveName)
    {
        if (remainingAchievements.Contains(achieveName))
        {
            bufferedText = bufferedText + "\nAchievement Unlocked: " + achieveName;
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
