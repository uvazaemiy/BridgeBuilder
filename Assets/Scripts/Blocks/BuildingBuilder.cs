using System;
using UnityEngine;

public class BuildingBuilder : MonoBehaviour
{
    [SerializeField] private Transform sectionsRoot;
    [SerializeField] private float unloadInterval = 0.3f;
    [Space]
    [SerializeField] private int materialsForSection = 6;
    [SerializeField] private Material buildMaterial;
    [SerializeField] private Material unBuildMaterial;
    [SerializeField] private MeshRenderer[] sections;
    private Collider[] allColliders;
    private BlockStack playerStack;
    private int builtCount;
    private int builtMaterials = 0;
    private float timer;

    public int BuiltCount => builtCount;
    public int TotalCount => sections.Length;
    public int MaterialsForSection => materialsForSection;
    public bool IsComplete => builtCount >= sections.Length;

    public event Action<int, int, bool> ProgressChanged;

    private void Awake()
    {
        allColliders = new Collider[sectionsRoot.childCount];
        
        for (int i = 0; i < sectionsRoot.childCount; i++)
        {
            if (sections[i] == null)
                return;
            
            allColliders[i] = sections[i].GetComponent<Collider>();
            allColliders[i].enabled = false;
            sections[i].material = unBuildMaterial;
        }
    }

    //PICKUP ZONE
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag != "Player")
            return;
        
        playerStack = other.GetComponent<BlockStack>();

        if (playerStack != null)
            timer = 0f;
    }

    private void OnTriggerExit(Collider other)
    {
        if(other.tag != "Player")
            return;
        
        playerStack = null;
    }

    private void Update()
    {
        if (playerStack == null || IsComplete)
            return;

        timer += Time.deltaTime;

        if (timer < unloadInterval)
            return;

        timer = 0f;

        AddMaterial();
        if (builtMaterials >= materialsForSection)
            BuildNextSection();
    }

    private void AddMaterial()
    {
        builtMaterials++;
        Transform block = playerStack.RemoveTopBlock();
        
        if (block == null)
            return;
        
        Destroy(block.gameObject);
        
        ProgressChanged?.Invoke(builtMaterials, materialsForSection, IsComplete);
    }

    private void BuildNextSection()
    {
        Transform block = playerStack.RemoveTopBlock();

        if (block == null)
            return;

        Destroy(block.gameObject);
        builtMaterials = 0;
        sections[builtCount].material = buildMaterial;
        allColliders[builtCount].enabled = true;
        builtCount++;

        ProgressChanged?.Invoke(builtMaterials, materialsForSection, IsComplete);
    }
}