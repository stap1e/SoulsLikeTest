using System;
using UnityEngine;

namespace SoulsLike
{
    [Serializable]
    public class AttributeValueEntry
    {
        [SerializeField] private PlayerAttributeType attribute;
        [SerializeField] private int value = 1;

        public PlayerAttributeType Attribute => attribute;
        public int Value => Mathf.Max(1, value);

        public AttributeValueEntry(PlayerAttributeType attribute, int value)
        {
            this.attribute = attribute;
            this.value = Mathf.Max(1, value);
        }

        public void SetValue(int newValue) => value = Mathf.Max(1, newValue);
    }
}
