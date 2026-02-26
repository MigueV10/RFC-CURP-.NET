using _02_razor.Models.Rfc;

namespace _02_razor.Services.Rfc
{
    public interface IRfcService
    {
        RfcComputationResult Calcular(RfcComputationRequest request);
    }
}
    