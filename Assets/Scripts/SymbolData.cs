using UnityEngine;

[CreateAssetMenu(fileName = "NewSymbolData", menuName = "SlotMachine/SymbolData")]
public class SymbolData : ScriptableObject
{
    [System.Serializable]
    public class Symbol
    {
        public int id;
        public Sprite icon;
        public int payoutMultiplier; // How much this symbol pays if all match
    }

    public Symbol[] symbols;
}
