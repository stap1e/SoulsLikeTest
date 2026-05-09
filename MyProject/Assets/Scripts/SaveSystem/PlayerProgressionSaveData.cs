using System;
using System.Collections.Generic;

namespace SoulsLike
{
    [Serializable]
    public class PlayerProgressionSaveData
    {
        public int currentLevel = 1;
        public int currentRunes;
        public int unspentAttributePoints;
        public List<AttributeValueSaveData> attributes = new();

        public static PlayerProgressionSaveData FromState(PlayerProgressionState state)
        {
            state ??= new PlayerProgressionState();
            state.EnsureAllAttributes();

            var saveData = new PlayerProgressionSaveData
            {
                currentLevel = state.CurrentLevel,
                currentRunes = state.CurrentRunes,
                unspentAttributePoints = state.UnspentAttributePoints
            };

            foreach (var entry in state.Attributes)
            {
                saveData.attributes.Add(new AttributeValueSaveData
                {
                    attribute = entry.Attribute,
                    value = entry.Value
                });
            }

            return saveData;
        }

        public PlayerProgressionState ToState()
        {
            var state = new PlayerProgressionState
            {
                CurrentLevel = Math.Max(1, currentLevel),
                CurrentRunes = Math.Max(0, currentRunes),
                UnspentAttributePoints = Math.Max(0, unspentAttributePoints)
            };

            if (attributes != null)
            {
                foreach (var entry in attributes)
                    state.SetAttributeValue(entry.attribute, entry.value);
            }

            state.EnsureAllAttributes();
            return state;
        }
    }

    [Serializable]
    public class AttributeValueSaveData
    {
        public PlayerAttributeType attribute;
        public int value = 1;
    }
}
