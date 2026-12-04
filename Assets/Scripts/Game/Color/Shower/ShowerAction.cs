using Assets.Scripts.Game.OtherGameObject.CheckingClothing;
using UnityEngine;

public class ShowerAction : MonoBehaviour
{
    private Shower _shower;

    private void Awake()
    {
        _shower = GetComponent<Shower>();
    }
    public void ChangeParticleColor()
    {
        
    }
}
