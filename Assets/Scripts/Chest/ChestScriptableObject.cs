// Assets/Scripts/ChestScriptableObject.cs 
using UnityEngine;
    
namespace ChestSystem.Chests
{
    [CreateAssetMenu(fileName = "NewChest", menuName = "Chests/Chest Scriptable Object")]
    public class ChestScriptableObject : ScriptableObject
    {
        [Header("Chest Info")]
        public string chestName;
        public Sprite chestIcon;
    
        [Header("Unlock Properties")]
        public int unlockDurationInMinutes;
    
        [Header("Rewards")]
        public int minCoins;
        public int maxCoins;
        public int minGems;
        public int maxGems;
    }
}
