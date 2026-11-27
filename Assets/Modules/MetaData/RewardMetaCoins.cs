using System.IO;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class RewardMetaCoins : MonoBehaviour
{
    private ExposedProperty metaValueReward = ExposedProperty.GetOrCreate<int>("statistic_roundMetaValue");
    private ExposedProperty metaValueCount = ExposedProperty.GetOrCreate<int>("meta_coins", "main_menu");

    public void AddReward()
    {
        metaValueCount.Add(metaValueReward.Value<int>());
        Save(metaValueCount.Int);
    }

    private static void Save(int value)
    {
        SaveLoadData.singleton.data.metaCoins = value;
        SaveLoadData.Save();
    }


    private class SaveData
    {
        public int metaCoins;
    }
}
