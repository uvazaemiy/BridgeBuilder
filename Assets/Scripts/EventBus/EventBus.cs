using System;

public static class EventBus
{
    public static Action<int> OnVolume;
    
    public static Action<int> OnAddGold;
    public static Action<int> OnSubGold;

    public static Action<int> OnGoldChange;
    
    public static Action<float> OnHealthChange;
}
