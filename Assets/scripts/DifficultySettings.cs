using UnityEngine;

public static class Difficulty
{
    [Range(0, 2)]
    public static int currDiff;

    public const int Easy = 0;
    public const int Medium = 1;
    public const int Hard = 2;
}

public static class DifficultySettings
{
    //note and obstacle settings
    public static readonly float[] noteMaxHeight = { 0.4f, 0.6f, 0.8f }; //max height addition to jump notes
    public static readonly float[] obstacleSizeMultiplier = { 0.8f, 0.95f, 1.1f }; //obstacle size multiplier
    public static readonly float[] noteSpawnDelay = { 0.5f, 0.45f, 0.4f }; //min time between notes
    public static readonly float[] movingSpeed = { 7f, 8f, 9f }; //speed of the scene moving
    public static readonly float[] noteSpawnThreshold = { 2f, 1.8f, 1.6f }; //volume change required to spawn note
    public static readonly float[] noteVerticalMoveAmount = { 0.4f, 0.5f, 0.6f }; //max height addition to floating notes
    public static readonly float[] obstacleMinHeight = { 0.2f, 0.1f, 0f }; //floating obstacle min spawn height

    //player settings
    public static readonly int[] playerHP = { 5, 4, 3 }; //player HP
    public static readonly float[] playerHPRegenTime = { 10f, 12.5f, 15f }; //time between taking damage and regening HP

    //trail particles settings, total of 46 trail particles on screen at every moment
    public static readonly float[] playerTrailVelocity = { -6f, -8f, -10 }; //trail particle effect velocity
    public static readonly float[] playerTrailLifetime = { 0.7f, 0.5f, 0.4f }; //trail particle effect lifetime
    public static readonly float[] playerTrailParticles = { 66f, 92f, 115f }; //trail particle effect number of particles
}