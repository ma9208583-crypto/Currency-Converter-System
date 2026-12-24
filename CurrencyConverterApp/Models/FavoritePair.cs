namespace CurrencyConverterApp.Models
{
    public class FavoritePair
    {
        public string FromCurrency { get; set; }

        public string ToCurrency { get; set; }

        public FavoritePair()
        {
        }

        public FavoritePair(string fromCurrency, string toCurrency)
        {
            FromCurrency = fromCurrency;
            ToCurrency = toCurrency;
        }
    }
}
