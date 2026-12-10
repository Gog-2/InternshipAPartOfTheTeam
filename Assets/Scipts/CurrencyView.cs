using System;
using TMPro;
using UnityEngine;

namespace Scipts
{
    public class CurrencyView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _text;
        [SerializeField] private TypeCurrency _type;
        public TypeCurrency Type { get { return _type; } }

        public void Start()
        {
            S_SpendingValue.ApplyCurrencyView(this);
        }

        public void ChangeValue(int value)
        {
            _text.text = value.ToString();
        }
    }
}