using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Portrait : MonoBehaviour
{
    public TMP_Text healthText;
    public Image HealthBar;
    public Combatant combatant;

    private void Update()
    {
        float healthPercent = (float)combatant.health / combatant.maxHealth;
        HealthBar.fillAmount = Mathf.Lerp(HealthBar.fillAmount, healthPercent, Time.deltaTime * 5);
        // healthText.text = $"{combatant.health}/{combatant.maxHealth}";
    }
}
