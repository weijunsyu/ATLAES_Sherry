

[System.Serializable] public class SaveData
{
    // World Data:
    public WorldData.WorldType worldType;
    public WorldData.GameEnding gameEnding;
    public bool[] bossesDefeated;
    public double finishGameTime;
    public double playTime;
    // Player Character Persistent Data:
    public int currentHP;
    public WeaponType primaryWeapon, secondaryWeapon;
    public int locationSceneIndex;


    //constructor
    public SaveData(WorldData worldData, PlayerCharacterData playerCharacterData)
    {
        // World Data
        this.worldType = worldData.GetWorldType();
        this.gameEnding = worldData.GetGameEnding();
        this.bossesDefeated = worldData.GetBossesDefeated();
        this.finishGameTime = worldData.GetFinishGameTime();
        this.playTime = worldData.GetPlayTime();
        // Player Character Persistent Data
        this.currentHP = playerCharacterData.GetCurrentHP();
        this.primaryWeapon = playerCharacterData.GetPrimaryWeapon();
        this.secondaryWeapon = playerCharacterData.GetSecondaryWeapon();
        this.locationSceneIndex = playerCharacterData.GetLocationSceneIndex();
    }
}
