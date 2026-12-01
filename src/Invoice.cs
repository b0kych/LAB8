using System;

namespace DeveloperTeam
{
    public class Invoice
    {
        public decimal Amount { get; }
        public bool IsPaid { get; private set; }

        internal Invoice(decimal amount)
        {
            if (amount <= 0m)
                throw new ArgumentOutOfRangeException(nameof(amount));
            Amount = amount;
        }

        // Повторная команда не меняет уже оплаченное состояние.
        public void Pay()
        {
            IsPaid = true;
        }
    }
}
