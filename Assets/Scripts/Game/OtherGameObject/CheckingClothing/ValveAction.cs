using UnityEngine;

public static class ValveAction
{
    static public void OnShower(ShowerStatus showerStatus)
    {
        showerStatus.ToggleShower();
    }
}
