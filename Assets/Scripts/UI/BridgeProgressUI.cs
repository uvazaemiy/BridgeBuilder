using UnityEngine;
using UnityEngine.UI;

public class BridgeProgressUI : MonoBehaviour
{
    [SerializeField] private BuildingBuilder buildingBuilder;
    [SerializeField] private Text progressText;

    private void OnEnable()
    {
        buildingBuilder.ProgressChanged += UpdateText;
        UpdateText(buildingBuilder.BuiltCount, buildingBuilder.MaterialsForSection);
    }

    private void OnDisable()
    {
        buildingBuilder.ProgressChanged -= UpdateText;
    }

    private void UpdateText(int built, int total, bool isComplete = false)
    {
        progressText.text = $"Brigde: {built}/{total}";
        
        gameObject.SetActive(!isComplete);
    }
}