using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable Objects/World Data")]
public class WorldData : ScriptableObject
{
    public enum GameEnding
    {
        UNFINISHED,
        BAD,
        GOOD,
        TRUE
    }

    public enum WorldType
    {
        UNSET,
        ADVENTURE,
        PREY,
        HUNTER
    }

    // Player Game Data
    private WorldType worldType = WorldType.UNSET;
    private GameEnding gameEnding = GameEnding.UNFINISHED;
    private bool[] bossesDefeated = new bool[GameConstants.TOTAL_NUMBER_BOSSES]; // Bosses that have been defeated
    private double finishGameTime = 0; // Holds the time for first clear of game
    private double playTime = 0; // Holds the total playtime of the player on this particular save


    // Class Functions:
    public void ResetAllWorldData()
    {
        ResetWorldType();
        ResetFinishedGame();
        ResetBossesDefeated();
        ResetGameEndingTime();
        ResetPlayTime();
    }

    public WorldType GetWorldType()
    {
        return worldType;
    }
    public void SetWorldType(WorldType value)
    {
        if (worldType == WorldType.UNSET)
        {
            worldType = value;
        }
    }
    public void ResetWorldType()
    {
        worldType = WorldType.UNSET;
    }
    public double GetFinishGameTime()
    {
        return finishGameTime;
    }
    public void SetFinishGameTime(double time)
    {
        if (finishGameTime > 0)
        {
            return;
        }
        finishGameTime = time;
    }
    public void ResetGameEndingTime()
    {
        finishGameTime = 0;
    }
    public GameEnding GetGameEnding()
    {
        return gameEnding;
    }
    public void SetGameEnding(GameEnding value)
    {
        gameEnding = value;
    }
    public void ResetFinishedGame()
    {
        gameEnding = 0;
    }
    public bool[] GetBossesDefeated()
    {
        return bossesDefeated;
    }
    public bool ModifyBossesDefeated(int index, bool value = true)
    {
        if (bossesDefeated[index] == value)
        {
            return false;
        }
        bossesDefeated[index] = value;
        return true;
    }
    public void ResetBossesDefeated()
    {
        System.Array.Clear(bossesDefeated, 0, bossesDefeated.Length);
    }
    public bool SetBossesDefeated(bool[] array)
    {
        if (array.Length == bossesDefeated.Length)
        {
            System.Array.Copy(array, bossesDefeated, bossesDefeated.Length);
            return true;
        }
        return false;
    }
    public double GetPlayTime()
    {
        return playTime;
    }
    public void AddToPlayTime(double valueToAdd)
    {
        playTime += valueToAdd;
    }
    public void ResetPlayTime()
    {
        playTime = 0;
    }
    public void SetPlayTime(double newPlayTime)
    {
        playTime = newPlayTime;
    }
}
