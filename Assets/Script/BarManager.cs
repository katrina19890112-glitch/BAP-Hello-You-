using UnityEngine;

public class BarManager : MonoBehaviour
{
    private JaugeManager Jauge;
    public int Drink = 0;

    public void Boisson(int mélange)
    {
        Drink += mélange;
    }

    public void servir()
    {
        Jauge.ChangeValue(Drink);
    }
}
