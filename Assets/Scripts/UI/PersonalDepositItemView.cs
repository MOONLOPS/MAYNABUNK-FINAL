using Maynabunk.Models;
using Maynabunk.Utils;
using TMPro;
using UnityEngine;

namespace Maynabunk.UI
{
    public class PersonalDepositItemView : MonoBehaviour
    {
        public TMP_Text DateText;
        public TMP_Text AmountText;

        public void Bind(PersonalDeposit deposit)
        {
            if (DateText != null)
                DateText.text = !string.IsNullOrEmpty(deposit.DateLabel)
                    ? deposit.DateLabel
                    : CurrencyFormatter.FormatDateId(deposit.CreatedAtUtc);

            if (AmountText != null)
                AmountText.text = CurrencyFormatter.FormatPlusRupiah(deposit.Amount);
        }
    }
}
