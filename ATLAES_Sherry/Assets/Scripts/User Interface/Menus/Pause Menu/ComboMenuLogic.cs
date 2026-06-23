using UnityEngine;

public class ComboMenuLogic : MonoBehaviour
{
    [SerializeField] private Canvas unarmed = null;
    [SerializeField] private Canvas magic = null;
    [SerializeField] private Canvas gun = null;
    [SerializeField] private Canvas katana = null;
    [SerializeField] private Canvas sword = null;
    [SerializeField] private Canvas greatsword = null;
    [SerializeField] private Canvas karambit = null;
    [SerializeField] private Canvas spear = null;
    [SerializeField] private Canvas naginata = null;

    private void Awake()
    {
        EnableUnarmedPanel();
    }
    public void EnableUnarmedPanel()
    {
        DisableAllPanels();
        unarmed.enabled = true;
    }
    public void EnableMagicPanel()
    {
        DisableAllPanels();
        magic.enabled = true;
    }
    public void EnableGunPanel()
    {
        DisableAllPanels();
        gun.enabled = true;
    }
    public void EnableKatanaPanel()
    {
        DisableAllPanels();
        katana.enabled = true;
    }
    public void EnableSwordPanel()
    {
        DisableAllPanels();
        sword.enabled = true;
    }
    public void EnableGreatswordPanel()
    {
        DisableAllPanels();
        greatsword.enabled = true;
    }
    public void EnableKarambitPanel()
    {
        DisableAllPanels();
        karambit.enabled = true;
    }
    public void EnableSpearPanel()
    {
        DisableAllPanels();
        spear.enabled = true;
    }
    public void EnableNaginataPanel()
    {
        DisableAllPanels();
        naginata.enabled = true;
    }
    public void DisableAllPanels()
    {
        unarmed.enabled = false;
        magic.enabled = false;
        gun.enabled = false;
        katana.enabled = false;
        sword.enabled = false;
        greatsword.enabled = false;
        karambit.enabled = false;
        spear.enabled = false;
        naginata.enabled = false;
    }
}
