using UnityEngine;

namespace SoulsLike
{
    [CreateAssetMenu(fileName = "LevelCostTable", menuName = "SoulsLike/Progression/Level Cost Table")]
    public class LevelCostTable : ScriptableObject
    {
        [SerializeField] private int[] levelUpCosts = { 100, 150, 200, 250, 300 };
        [SerializeField] private int fallbackBaseCost = 100;
        [SerializeField] private int fallbackStepCost = 50;

        public int GetCostForLevel(int currentLevel)
        {
            if (currentLevel < 1)
                currentLevel = 1;

            if (levelUpCosts != null && levelUpCosts.Length >= currentLevel)
                return Mathf.Max(1, levelUpCosts[currentLevel - 1]);

            int overflowIndex = currentLevel - Mathf.Max(1, levelUpCosts?.Length ?? 0);
            return Mathf.Max(1, fallbackBaseCost + Mathf.Max(0, overflowIndex) * fallbackStepCost);
        }
    }
}
