namespace converter_rupiah.Models
{
    public class Currency
    {
        public int Id { get; set; }
        public string Country { get; set; }
        public string Name { get; set; }
        public string Abbreviation { get; set; }
    }

    public class Period
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class ExchangeRate
    {
        public int Id { get; set; }
        public int PeriodId { get; set; }
        public int CurrencyId { get; set; }
        public decimal Rate { get; set; }
    }
}