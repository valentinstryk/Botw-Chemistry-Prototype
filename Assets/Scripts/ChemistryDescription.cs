using UnityEngine;

namespace DefaultNamespace
{
    public abstract class ChemistryDescription : ScriptableObject
    {
        [field: SerializeField]  public bool Conductive { get; protected set; }
        [field: SerializeField] public bool Flammable { get; protected set; }
    }
}