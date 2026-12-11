using System;
using UnityEngine;

public sealed class MageExperience : MonoBehaviour
{
    [SerializeField, Range(1, 60)] private int level = 1;
    [SerializeField, Min(0)] private int currentExperience;
    [SerializeField, Min(1f)] private float experienceMultiplier = 1f;
    [SerializeField, Range(1, 60)] private int levelLimit = 20;

    private int initialThreshold = 10;
    private int xpIncreasePerLevel = 2;

    public int Level => level;
    public int LevelLimit => levelLimit;
    public int CurrentExperience => currentExperience;
    public int ExperienceToNextLevel => RequiredExperienceForLevel(level);
    public float ExperienceMultiplier => experienceMultiplier;
    public event Action<int> LevelReached;

    public int RequiredExperienceForLevel(int currentLevel) =>
        currentLevel >= levelLimit ? 0 : initialThreshold + xpIncreasePerLevel * Mathf.Max(0, currentLevel - 1);

    public void ConfigureCurve(int initial, int increase, int limit)
    {
        initialThreshold = Mathf.Max(1, initial);
        xpIncreasePerLevel = Mathf.Max(0, increase);
        SetLevelLimit(limit);
    }

    public void SetLevelLimit(int value)
    {
        levelLimit = Mathf.Clamp(value, 1, 60);
        level = Mathf.Min(level, levelLimit);
        if (level >= levelLimit) currentExperience = 0;
    }

    public void AddExperience(int baseAmount)
    {
        if (baseAmount <= 0 || level >= levelLimit) return;
        currentExperience += Mathf.Max(1, Mathf.RoundToInt(baseAmount * experienceMultiplier));
        while (level < levelLimit && currentExperience >= ExperienceToNextLevel)
        {
            currentExperience -= ExperienceToNextLevel;
            level++;
            LevelReached?.Invoke(level);
        }
        if (level >= levelLimit) currentExperience = 0;
    }

    internal void RestoreProgress(int restoredLevel, int xp)
    {
        level = Mathf.Clamp(restoredLevel, 1, levelLimit);
        currentExperience = Mathf.Clamp(xp, 0, Mathf.Max(0, ExperienceToNextLevel - 1));
    }

    public void SetExperienceMultiplier(float value)
    {
        experienceMultiplier = Mathf.Max(1f, value);
    }
}
