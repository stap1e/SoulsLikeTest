using System;
using System.Collections.Generic;

namespace SoulsLike
{
    [Serializable]
    public class PlayerProgressionState
    {
        public int CurrentLevel = 1;
        public int CurrentRunes;
        public int UnspentAttributePoints;
        public List<AttributeValueEntry> Attributes = new();

        public int GetAttributeValue(PlayerAttributeType attribute)
        {
            EnsureAllAttributes();
            foreach (var entry in Attributes)
            {
                if (entry.Attribute == attribute)
                    return entry.Value;
            }

            return 1;
        }

        public void SetAttributeValue(PlayerAttributeType attribute, int value)
        {
            EnsureAllAttributes();
            foreach (var entry in Attributes)
            {
                if (entry.Attribute == attribute)
                {
                    entry.SetValue(value);
                    return;
                }
            }

            Attributes.Add(new AttributeValueEntry(attribute, value));
        }

        public void EnsureAllAttributes()
        {
            Attributes ??= new List<AttributeValueEntry>();
            EnsureAttribute(PlayerAttributeType.Vigor);
            EnsureAttribute(PlayerAttributeType.Endurance);
            EnsureAttribute(PlayerAttributeType.Strength);
            EnsureAttribute(PlayerAttributeType.Dexterity);
        }

        void EnsureAttribute(PlayerAttributeType attribute)
        {
            foreach (var entry in Attributes)
            {
                if (entry.Attribute == attribute)
                    return;
            }

            Attributes.Add(new AttributeValueEntry(attribute, 1));
        }
    }
}
