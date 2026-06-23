using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class TrainingSingleplayerLogic : MonoBehaviour
{
    //[SerializeField] private SceneLoaderRef sceneLoader = null;
    [SerializeField] private TrainingSingleplayerData trainingData = null;
    [SerializeField] private Image alphaMask = null;

    [Header("Left Character Select")]
    [SerializeField] private Toggle leftCharacterToggle = null;
    [SerializeField] private Image leftCharacterImage = null;
    [SerializeField] private Image leftCharacterStaticImage = null;
    [SerializeField] private Button leftPrimaryButton = null;
    [SerializeField] private Image leftPrimaryImage = null;
    [SerializeField] private Button leftSecondaryButton = null;
    [SerializeField] private Image leftSecondaryImage = null;
    [Header("Right Character Select")]
    [SerializeField] private Toggle rightCharacterToggle = null;
    [SerializeField] private Image rightCharacterImage = null;
    [SerializeField] private Image rightCharacterStaticImage = null;
    [SerializeField] private Button rightPrimaryButton = null;
    [SerializeField] private Image rightPrimaryImage = null;
    [SerializeField] private Button rightSecondaryButton = null;
    [SerializeField] private Image rightSecondaryImage = null;
    [Header("Weapon Select")]
    [SerializeField] private Canvas weaponSelectCanvas = null;
    [SerializeField] private Button unarmedWeaponButton = null;
    [SerializeField] private Button magicWeaponButton = null;
    [SerializeField] private Button gunWeaponButton = null;
    [SerializeField] private Button katanaWeaponButton = null;
    [SerializeField] private Button swordWeaponButton = null;
    [SerializeField] private Button greatswordWeaponButton = null;
    [SerializeField] private Button daggerWeaponButton = null;
    [SerializeField] private Button spearWeaponButton = null;
    [SerializeField] private Button naginataWeaponButton = null;
    [Header("Sprites")]
    [SerializeField] private Sprite[] characterSprites = null;
    [SerializeField] private Sprite unarmedSprite = null;
    [SerializeField] private Sprite magicSprite = null;
    [SerializeField] private Sprite gunSprite = null;
    [SerializeField] private Sprite katanaSprite = null;
    [SerializeField] private Sprite swordSprite = null;
    [SerializeField] private Sprite greatswordSprite = null;
    [SerializeField] private Sprite daggerSprite = null;
    [SerializeField] private Sprite spearSprite = null;
    [SerializeField] private Sprite naginataSprite = null;

    private Coroutine animate = null;
    private SceneLoader sceneLoader = null;

    private void Awake()
    {
        sceneLoader = FindObjectOfType<MasterManager>().GetComponentInChildren<SceneLoader>();
    }

    private void OnEnable()
    {
        ResetData();
        InitMenu();
    }

    private void RunAnimation()
    {
        StopAnimation();

        if (trainingData.isLeftPlayer)
        {
            animate = StartCoroutine(AnimateRoutine(characterSprites, leftCharacterImage));
        }
        else
        {
            animate = StartCoroutine(AnimateRoutine(characterSprites, rightCharacterImage));
        }
        
    }
    private void StopAnimation()
    {
        if (animate != null)
        {
            StopCoroutine(animate);
        }
    }
    private IEnumerator AnimateRoutine(Sprite[] sprites, Image image)
    {
        while (true)
        {
            for (int i = 0; i < sprites.Length; i++)
            {
                SetSprite(sprites[i], image);
                yield return new WaitForSeconds(PlayerTimings.IDLE_TIMES[i]);
            }
        }
    }
    private void SetSprite(Sprite sprite, Image image)
    {
        image.sprite = sprite;
    }
    public void StartTraining()
    {
        sceneLoader.AsyncLoadSceneByIndex(trainingData.stageSceneIndex);
    }
    public void SelectLeftPlayer(bool isLeft)
    {
        trainingData.isLeftPlayer = isLeft;
        SetWeaponColor();
        ToggleCharacterStaticImage();
        RunAnimation();
    }
    public void SelectRightPlayer(bool isRight)
    {
        trainingData.isLeftPlayer = !isRight;
        SetWeaponColor();
        ToggleCharacterStaticImage();
        RunAnimation();
    }

    public void SelectWeaponButton(int weaponSlot)
    {
        trainingData.tempWeaponSelector = weaponSlot;
        alphaMask.enabled = true;
        weaponSelectCanvas.enabled = true;
        DisableInvalidWeapons(weaponSlot);
    }
    public void SelectWeaponFinal(int weaponType)
    {
        WeaponType weapon = (WeaponType)weaponType;
        alphaMask.enabled = false;
        weaponSelectCanvas.enabled = false;

        switch (trainingData.tempWeaponSelector)
        {
            case TrainingSingleplayerData.LEFT_PRIMARY:
                trainingData.leftPrimary = weapon;
                leftPrimaryImage.sprite = GetWeaponSprite(weapon);
                break;
            case TrainingSingleplayerData.LEFT_SECONDARY:
                trainingData.leftSecondary = weapon;
                leftSecondaryImage.sprite = GetWeaponSprite(weapon);
                break;
            case TrainingSingleplayerData.RIGHT_PRIMARY:
                trainingData.rightPrimary = weapon;
                rightPrimaryImage.sprite = GetWeaponSprite(weapon);
                break;
            case TrainingSingleplayerData.RIGHT_SECONDARY:
                trainingData.rightSecondary = weapon;
                rightSecondaryImage.sprite = GetWeaponSprite(weapon);
                break;
        }
    }

    public void ToggleOnStage(int stageIndex)
    {
        trainingData.stageSceneIndex = stageIndex;
    }

    private void ResetData()
    {
        trainingData.isLeftPlayer = true;
        trainingData.leftPrimary = WeaponType.KATANA;
        trainingData.leftSecondary = WeaponType.GUN;
        trainingData.rightPrimary = WeaponType.KATANA;
        trainingData.rightSecondary = WeaponType.GUN;
        trainingData.stageSceneIndex = TrainingSingleplayerData.CLASSIC_INDEX;
    }
    private void InitMenu()
    {
        leftCharacterToggle.isOn = trainingData.isLeftPlayer;
        leftPrimaryImage.sprite = GetWeaponSprite(trainingData.leftPrimary);
        leftSecondaryImage.sprite = GetWeaponSprite(trainingData.leftSecondary);
        rightPrimaryImage.sprite = GetWeaponSprite(trainingData.rightPrimary);
        rightSecondaryImage.sprite = GetWeaponSprite(trainingData.rightSecondary);

        SetWeaponColor();
        ToggleCharacterStaticImage();
        RunAnimation();
    }
    private void ToggleCharacterStaticImage()
    {
        if (trainingData.isLeftPlayer)
        {
            leftCharacterStaticImage.enabled = false;
            rightCharacterStaticImage.enabled = true;
        }
        else
        {
            rightCharacterStaticImage.enabled = false;
            leftCharacterStaticImage.enabled = true;
        }
    }
    private void EnableAllWeapons()
    {
        unarmedWeaponButton.interactable = true;
        magicWeaponButton.interactable = true;
        gunWeaponButton.interactable = true;
        katanaWeaponButton.interactable = true;
        swordWeaponButton.interactable = true;
        greatswordWeaponButton.interactable = true;
        daggerWeaponButton.interactable = true;
        spearWeaponButton.interactable = true;
        naginataWeaponButton.interactable = true;
    }
    private void DisableWeapon(Button disabledWeapon)
    {
        disabledWeapon.interactable = false;
    }
    private void DisableInvalidWeapons(int weaponSlot)
    {
        EnableAllWeapons();
        switch (weaponSlot)
        {
            case TrainingSingleplayerData.LEFT_PRIMARY:
                DisableWeapon(GetWeaponButton(trainingData.leftPrimary));
                DisableWeapon(GetWeaponButton(trainingData.leftSecondary));
                break;
            case TrainingSingleplayerData.LEFT_SECONDARY:
                DisableWeapon(GetWeaponButton(trainingData.leftSecondary));
                DisableWeapon(GetWeaponButton(trainingData.leftPrimary));
                break;
            case TrainingSingleplayerData.RIGHT_PRIMARY:
                DisableWeapon(GetWeaponButton(trainingData.rightPrimary));
                DisableWeapon(GetWeaponButton(trainingData.rightSecondary));
                break;
            case TrainingSingleplayerData.RIGHT_SECONDARY:
                DisableWeapon(GetWeaponButton(trainingData.rightSecondary));
                DisableWeapon(GetWeaponButton(trainingData.rightSecondary));
                break;
        }
    }
    private void SetWeaponColor()
    {
        if (trainingData.isLeftPlayer)
        {
            leftPrimaryImage.color = GameConstants.TRUE_WHITE;
            leftSecondaryImage.color = GameConstants.TRUE_WHITE;
            rightPrimaryImage.color = GameConstants.DARK_GREY;
            rightSecondaryImage.color = GameConstants.DARK_GREY;
        }
        else
        {
            leftPrimaryImage.color = GameConstants.DARK_GREY;
            leftSecondaryImage.color = GameConstants.DARK_GREY;
            rightPrimaryImage.color = GameConstants.TRUE_WHITE;
            rightSecondaryImage.color = GameConstants.TRUE_WHITE;
        }
    }
    private Sprite GetWeaponSprite(WeaponType weapon)
    {
        switch (weapon)
        {
            case WeaponType.UNARMED:
                return unarmedSprite;
            case WeaponType.MAGIC:
                return magicSprite;
            case WeaponType.GUN:
                return gunSprite;
            case WeaponType.KATANA:
                return katanaSprite;
            case WeaponType.SWORD:
                return swordSprite;
            case WeaponType.GREATSWORD:
                return greatswordSprite;
            case WeaponType.DAGGER:
                return daggerSprite;
            case WeaponType.SPEAR:
                return spearSprite;
            case WeaponType.NAGINATA:
                return naginataSprite;
            default:
                return null;
        }
    }
    private Button GetWeaponButton(WeaponType weapon)
    {
        switch (weapon)
        {
            case WeaponType.UNARMED:
                return unarmedWeaponButton;
            case WeaponType.MAGIC:
                return magicWeaponButton;
            case WeaponType.GUN:
                return gunWeaponButton;
            case WeaponType.KATANA:
                return katanaWeaponButton;
            case WeaponType.SWORD:
                return swordWeaponButton;
            case WeaponType.GREATSWORD:
                return greatswordWeaponButton;
            case WeaponType.DAGGER:
                return daggerWeaponButton;
            case WeaponType.SPEAR:
                return spearWeaponButton;
            case WeaponType.NAGINATA:
                return naginataWeaponButton;
            default:
                return null;
        }
    }
}
