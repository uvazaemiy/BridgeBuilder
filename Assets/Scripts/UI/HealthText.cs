using UnityEngine;
using UnityEngine.UI;

public class HealthText: MonoBehaviour
{
    [SerializeField] private Text healthText;

    private void OnEnable()
    {
        EventBus.OnHealthChange += UpdateText;
    }
    
    private void OnDisable()
    {
        EventBus.OnHealthChange -= UpdateText;
    }

    
    
    private void UpdateText(float value)
    {
        healthText.text = "Helath: " + value.ToString();
    }
}
