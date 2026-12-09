using HomeLog.Models;

namespace HomeLog.Services
{
    public interface IArizaServisi
    {
        Task<string> OneriAlAsync(Cihaz cihaz, string sorun);
    }
}