using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverterApp.Models
{
    public interface IFileStorage
    {
        ExchangeRateData ReadExchangeRateFile(string filePath);
    }
}
