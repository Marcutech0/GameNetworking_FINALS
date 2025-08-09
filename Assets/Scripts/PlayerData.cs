using System;

[Serializable]
public class Position
{
    public float X;
    public float Y;
    public float Z;
}

[Serializable]
public class PlayerData
{
    public string playerName;
    public int playerHealth;
    public int score;
    public Position playerPosition;
}
