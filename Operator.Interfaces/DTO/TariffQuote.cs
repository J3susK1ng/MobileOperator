namespace Operator.Interfaces.DTO
{
    public sealed class TariffQuote
    {
        public int InternetMb { get; private set; }
        public int Local { get; private set; }
        public int Intercity { get; private set; }
        public int International { get; private set; }
        public long BaseFee { get; private set; }
        public long InternetFee { get; private set; }
        public long LocalFee { get; private set; }
        public long IntercityFee { get; private set; }
        public long InternationalFee { get; private set; }
        public long Total { get; private set; }

        public TariffQuote(int internetMb, int local, int intercity, int international,
            long baseFee, long internetFee, long localFee, long intercityFee, long internationalFee, long total)
        {
            InternetMb = internetMb;
            Local = local;
            Intercity = intercity;
            International = international;
            BaseFee = baseFee;
            InternetFee = internetFee;
            LocalFee = localFee;
            IntercityFee = intercityFee;
            InternationalFee = internationalFee;
            Total = total;
        }
    }
}
