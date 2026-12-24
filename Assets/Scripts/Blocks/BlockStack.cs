using System;
using System.Collections.Generic;
using UnityEngine;

public class BlockStack : MonoBehaviour
{
    [SerializeField] private Transform stackPoint;
    [SerializeField] private float blockHeight = 0.3f;
    [Space]
    [SerializeField] private List<Transform> blocks = new List<Transform>();

    public int Count => blocks.Count;

    public event Action<int> OnCountChanged;

    public void AddBlock(Transform block)
    {
        block.SetParent(stackPoint);
        block.localPosition = new Vector3(0f, blocks.Count * blockHeight, 0f);
        block.localRotation = Quaternion.identity;

        blocks.Add(block);
        OnCountChanged?.Invoke(blocks.Count);
    }
    
    public Transform RemoveTopBlock()
    {
        if (blocks.Count == 0)
            return null;

        int lastIndex = blocks.Count - 1;
        Transform block = blocks[lastIndex];
        blocks.RemoveAt(lastIndex);

        OnCountChanged?.Invoke(blocks.Count);
        return block;
    }
}