using UnityEngine;

public static class GameSessionData
{
    public static int keysCollected = 0;

    public static int pointsPerKey = 300;

    public static bool missionWon = false;

    public static bool missionFailed = false;

    public static float completionTime = 0f;

    public static int FinalScore
    {
        get
        {
            return keysCollected * pointsPerKey;
        }
    }

    public static void BeginLevel()
    {
        keysCollected = 0;
        missionWon = false;
        missionFailed = false;
        completionTime = 0f;
    }

    public static void CompleteLevel(float time)
    {
        missionWon = true;
        missionFailed = false;
        completionTime = time;
    }

    public static void FailLevel(float time)
    {
        missionWon = false;
        missionFailed = true;
        completionTime = time;
    }
}
