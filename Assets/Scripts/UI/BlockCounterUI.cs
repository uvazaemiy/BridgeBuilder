using UnityEngine;
using UnityEngine.UI;

public class BlockCounterUI : MonoBehaviour
{
    [SerializeField] private BlockStack blockStack;
    [SerializeField] private Text counterText;

    private void OnEnable()
    {
        blockStack.OnCountChanged += UpdateText;
        UpdateText(blockStack.Count);
    }

    private void OnDisable()
    {
        blockStack.OnCountChanged -= UpdateText;
    }

    private void UpdateText(int count)
    {
        counterText.text = $"Блоки: {count}";
    }
}