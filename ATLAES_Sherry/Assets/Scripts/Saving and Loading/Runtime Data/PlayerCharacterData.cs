using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable Objects/Player Character Data")]
public class PlayerCharacterData : ScriptableObject
{
    private int currentHP = GameConstants.MAX_HP; // Blood (Hit Points) (HP)
    private int recoveryHP = GameConstants.MAX_HP; // HP that can be recovered (0 <= currentHP <= recoverableHP < 100)
    private WeaponType primaryWeapon, secondaryWeapon = WeaponType.NONE;
    private int locationSceneIndex = GameConstants.TUTORIAL_LEVEL_INDEX;

    public void ResetAllPlayerCharacterPersistentData()
    {
        currentHP = GameConstants.MAX_HP;
        recoveryHP = GameConstants.MAX_HP;
        primaryWeapon = secondaryWeapon = WeaponType.NONE;
        locationSceneIndex = GameConstants.TUTORIAL_LEVEL_INDEX;
    }
    public int GetLocationSceneIndex()
    {
        return locationSceneIndex;
    }
    public void SetLocationSceneIndex(int index)
    {
        locationSceneIndex = index;
    }
    public int GetCurrentHP()
    {
        return currentHP;
    }
    public void SetCurrentHP(int value)
    {
        if (value < 0)
        {
            value = 0;
        }
        else if (value > GameConstants.MAX_HP)
        {
            value = GameConstants.MAX_HP;
        }
        currentHP = value;
    }
    public int GetRecoveryHP()
    {
        return recoveryHP;
    }
    public void SetRecoveryHP(int value)
    {
        if (value < 0)
        {
            value = 0;
        }
        else if (value > GameConstants.MAX_HP)
        {
            value = GameConstants.MAX_HP;
        }
        recoveryHP = value;
    }
    // Return false if health falls to 0, true otherwise.
    public bool ModHealth(int value, bool recoverableHP = false, bool force = false)
    {
        int newHP = currentHP + value;
        newHP = Mathf.Clamp(newHP, 0, GameConstants.MAX_HP);

        if (newHP <= 0)
        {
            currentHP = 0;
            return false;
        }

        if (newHP < currentHP) // If health went down
        {
            currentHP = newHP;
            if (!recoverableHP)
            {
                recoveryHP = currentHP;
            }
        }
        else // If health went up
        {
            if (recoveryHP < newHP) // If new health value is more than what is allowed to be recovered
            {
                if (!force) // If we are to respect the recovery bar value
                {
                    currentHP = recoveryHP;
                }
                else // If we are to force the new health value
                {
                    currentHP = newHP;
                    recoveryHP = currentHP;
                }
            }
            else // If new health value is less than what is allowed to be recovered
            {
                currentHP = newHP;
            }
        }

        return true;
    }
    public void ResetRecoveryHP()
    {
        recoveryHP = currentHP;
    }
    public void SwapWeapons()
    {
        WeaponType oldPrimary = GetPrimaryWeapon();
        WeaponType oldSecondary = GetSecondaryWeapon();

        SetPrimaryWeapon(oldSecondary);
        SetSecondaryWeapon(oldPrimary);
    }
    public WeaponType GetPrimaryWeapon()
    {
        return primaryWeapon;
    }
    public void SetPrimaryWeapon(WeaponType weapon)
    {
        primaryWeapon = weapon;
    }
    public WeaponType GetSecondaryWeapon()
    {
        return secondaryWeapon;
    }
    public void SetSecondaryWeapon(WeaponType weapon)
    {
        secondaryWeapon = weapon;
    }

    public (WeaponType primaryWeapon, WeaponType secondaryWeapon) GetWeapons()
    {
        return (primaryWeapon, secondaryWeapon);
    }

    public void SetWeapons(WeaponType weapon)
    {
        SetWeapons(weapon, weapon);
    }
    public void SetWeapons(WeaponType primaryWeapon, WeaponType secondaryWeapon)
    {
        SetPrimaryWeapon(primaryWeapon);
        SetSecondaryWeapon(secondaryWeapon);
    }
}
