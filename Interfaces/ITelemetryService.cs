using WebApplication2.Models;

namespace WebApplication2.Interfaces
{
    public interface ITelemetryService
    {
        void PostData(Telemetry data);
        string GetData(string clientId);
    }
}
