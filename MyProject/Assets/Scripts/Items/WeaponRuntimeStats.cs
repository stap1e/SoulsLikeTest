using System;

namespace SoulsLike
{
    [Serializable]
    public class WeaponRuntimeStats
    {
        public WeaponDefinition Definition;
        public int UpgradeLevel;
        public float LightDamage;
        public float LightStaminaCost;
        public float LightRange;
        public float LightAngle;
        public float HeavyDamage;
        public float HeavyStaminaCost;
        public float HeavyRange;
        public float HeavyAngle;
        public int StrengthRequirement;
        public int DexterityRequirement;
        public bool MeetsRequirements;
    }
}
