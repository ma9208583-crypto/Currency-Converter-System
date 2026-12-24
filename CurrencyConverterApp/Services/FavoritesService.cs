using System.Collections.Generic;
using System.Linq;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    public class FavoritesService
    {
        private List<FavoritePair> favorites;

        public FavoritesService()
        {
            favorites = new List<FavoritePair>();
        }

        // إضافة زوج عملات إلى المفضلة
        public bool AddFavorite(string fromCurrency, string toCurrency)
        {
            if (string.IsNullOrWhiteSpace(fromCurrency) ||
                string.IsNullOrWhiteSpace(toCurrency))
                return false;

            if (fromCurrency == toCurrency)
                return false;

            bool exists = favorites.Any(f =>
                f.FromCurrency == fromCurrency &&
                f.ToCurrency == toCurrency);

            if (exists)
                return false;

            favorites.Add(new FavoritePair(fromCurrency, toCurrency));

            return true;
        }

        // الحصول على قائمة المفضلة
        public List<FavoritePair> GetFavorites()
        {
            return new List<FavoritePair>(favorites);
        }

        // حذف زوج عملات محدد
        public bool RemoveFavorite(string fromCurrency, string toCurrency)
        {
            FavoritePair favorite = favorites.FirstOrDefault(f =>
                f.FromCurrency == fromCurrency &&
                f.ToCurrency == toCurrency);

            if (favorite == null)
                return false;

            favorites.Remove(favorite);
            return true;
        }

        // حذف جميع التحويلات المفضلة
        public void ClearFavorites()
        {
            favorites.Clear();
        }
    }
}
