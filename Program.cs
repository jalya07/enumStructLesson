namespace enumStruct1;

class Program
{
    static void Main(string[] args)
    {
        double azn = 100;
        double converted = Exchange(Currency.Usd,azn) ;
        Console.WriteLine($"{azn} azn - {converted} usd");
        
    }
    public static double Exchange(Enum currency, double azn)
    {
        if (currency is Currency)
        {
            //Currency currency1 = (Currency)currency;
            switch (currency)
            {
                case Currency.Eur:
                    return azn * 1.98;
                    break;
                case Currency.Usd:
                    return azn * 1.7;
                    break;
                case Currency.Try:
                    return azn * 24.90;
                    break;
                default:
                    return 0;
            }
        }
        else
            return 0;

    }
}

