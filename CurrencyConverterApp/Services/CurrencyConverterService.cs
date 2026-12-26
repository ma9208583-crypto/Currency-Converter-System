using System;

namespace CurrencyConverterApp.Services
{
    public class CurrencyConverterService
    {
        public decimal ConvertCurrency(
            decimal amount,
            decimal fromRate,
            decimal toRate)
        {
            if (amount < 0)
                throw new ArgumentException("المبلغ لا يمكن أن يكون سالباً");

            if (fromRate <= 0 || toRate <= 0)
                throw new ArgumentException("أسعار العملات يجب أن تكون أكبر من صفر");

            decimal result = amount * (toRate / fromRate);

            return Math.Round(result, 4);
        }
    }
}
