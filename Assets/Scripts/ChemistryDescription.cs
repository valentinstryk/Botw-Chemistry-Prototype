using UnityEngine;

namespace DefaultNamespace
{
    [CreateAssetMenu(fileName = "ChemistryDescription", menuName = "ScriptableObjects/ChemistryDescription")]
    public class ChemistryDescription : ScriptableObject
    {
        [field: SerializeField] public bool Conductive { get; protected set; }
        [field: SerializeField] public bool Flammable { get; protected set; }
        [field: SerializeField] public GameObject ChemistryPrefab { get; protected set; }
        
        
    }
}