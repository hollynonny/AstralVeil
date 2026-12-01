using System.Collections.Generic;
using UnityEngine;

namespace BossFol
{
    [System.Serializable]
    public struct AttackWeight
    {
        public string attackName;
        public float weight;
    }
    
    [System.Serializable]
    public struct PhaseSettings
    {
        public float moveSpeedMultiplier;
        public float attackSpeedMultiplier;
        public float comboChance;

        public List<AttackWeight> attackWeights;

        public float GetWeight(string attackName)
        {
            foreach (var aw in attackWeights)
            {
                if(aw.attackName == attackName) return aw.weight;
            }

            return 0.0f;
        }
    }
}
