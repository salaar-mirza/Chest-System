// Assets/Scripts/ChestScriptableObject.cs 
using UnityEngine;
    
namespace ChestSystem.Chests
{
    [CreateAssetMenu(fileName = "NewChest", menuName = "Chests/Chest Scriptable Object")]
    public class ChestScriptableObject : ScriptableObject
    {
        [Header("Chest Info")]
        public string ChestName;
        public Sprite ChestIcon;
        public Sprite UnlockedIcon;
    
        [Header("Unlock Properties")]
        public float UnlockDurationInMinutes;
    
        [Header("Rewards")]
        public int MinCoins;
        public int MaxCoins;
        public int MinGems;
        public int MaxGems;
    }
}
