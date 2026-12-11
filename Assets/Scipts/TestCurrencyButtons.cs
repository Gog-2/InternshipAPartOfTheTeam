using UnityEngine;


namespace Сurrency
{
    public class TestCurrencyButtons : MonoBehaviour
    {
        [SerializeField] private TypeCurrency _typeCurrency;
        public void AddCoins(int amount)
        {
            S_SpendingCurrency.AddCurrency(_typeCurrency,amount);
        }

        public void TrySpend(int amount)
        {
            if (S_SpendingCurrency.TrySpendCurrency(_typeCurrency, amount))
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