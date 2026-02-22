namespace _02_razor.Models.Rfc
{
    public class RfcComputationResult
    {
        public string RFC10 { get; set; } = string.Empty;
        public string Homonimia { get; set; } = string.Empty;
        public char DigitoVerificador { get; set; }
        public string RFCHomoClave => $"{Homonimia}{DigitoVerificador}";
        public string RFC13 => $"{RFC10}{Homonimia}{DigitoVerificador}";
        public string CURP { get; set; } = string.Empty;
    }
}
