using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PlayerCombos
{
    protected LookupTree<PlayerInputs.InputActionValue, IState> lightComboTree;
    protected LookupTree<PlayerInputs.InputActionValue, IState> mediumComboTree;
    protected LookupTree<PlayerInputs.InputActionValue, IState> heavyComboTree;

    public PlayerCombos()
    {
        //lightComboTree = new LookupTree<PlayerInputs.InputActionValue, IState>(PlayerInputs.InputActionValue.LIGHT_PRESS);
        //mediumComboTree = new LookupTree<PlayerInputs.InputActionValue, IState>(PlayerInputs.InputActionValue.MEDIUM_PRESS);
        //heavyComboTree = new LookupTree<PlayerInputs.InputActionValue, IState>(PlayerInputs.InputActionValue.HEAVY_PRESS);
    }
    public IState GetCombo(List<PlayerInputs.InputActionValue> comboInputs)
    {
        LookupTree<PlayerInputs.InputActionValue, IState> comboTree = null;

        switch (comboInputs[0])
        {
            case PlayerInputs.InputActionValue.LIGHT_PRESS:
                comboTree = lightComboTree;
                break;
            case PlayerInputs.InputActionValue.MEDIUM_PRESS:
                comboTree = mediumComboTree;
                break;
            case PlayerInputs.InputActionValue.HEAVY_PRESS:
                comboTree = heavyComboTree;
                break;
        }
        return comboTree.Lookup(comboInputs);
    }
    /*
    public List<PlayerInputs.InputActionValue> LookupCombo(IState comboState)
    {
        
    }
    */

    // Add combo into the list in reverse execution order
    public void AddCombo(IState comboState, List<PlayerInputs.InputActionValue> comboInputs)
    {
        LookupTree<PlayerInputs.InputActionValue, IState> comboTree = null;

        switch (comboInputs[0])
        {
            case PlayerInputs.InputActionValue.LIGHT_PRESS:
                comboTree = lightComboTree;
                break;
            case PlayerInputs.InputActionValue.MEDIUM_PRESS:
                comboTree = mediumComboTree;
                break;
            case PlayerInputs.InputActionValue.HEAVY_PRESS:
                comboTree = heavyComboTree;
                break;
        }
        
        if (comboTree != null)
        {
            comboTree.AddPath(comboState, comboInputs);
        }
    }

    public void PrintTrees(Action<string> printer)
    {
        lightComboTree.Print(printer);
        mediumComboTree.Print(printer);
        heavyComboTree.Print(printer);
    }
}


