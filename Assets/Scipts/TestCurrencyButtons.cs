using System;
using UnityEngine;

namespace Scipts
{
    public class TestCurrencyButtons : MonoBehaviour
    {
        [SerializeField] private TypeCurrency _typeCurrency;
        public void AddCoins(int amount)
        {
            S_SpendingValue.AddCurrency(_typeCurrency,amount);
        }

        public void TrySpend(int amount)
        {
            if (S_SpendingValue.TrySpendCurrency(_typeCurrency, amount))
            {
                Debug.Log("Spend");
            }
            else
            {
                Debug.Log("Not Spend");
            }
        }
    }
}