using UnityEngine;

namespace DefaultNamespace
{
    public abstract class MaterialDesc : MonoBehaviour
    {
        [field: SerializeField] public ChemistryDescription Desc { get; protected set; }
        //   [field: SerializeField] public GameObject BurnTrigger { get; protected set; }
        [field: SerializeField] public bool IsFlammable { get; protected set; }
        [field: SerializeField] public bool IsConductivity { get; protected set; }

        public bool isBurning;
    }
}