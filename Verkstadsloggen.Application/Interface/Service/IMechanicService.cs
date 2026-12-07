using Verkstadsloggen.Application.Models;
using Verkstadsloggen.Domain.Models;

namespace Verkstadsloggen.Application.Interface.Service
{
    public interface IMechanicService
    {
        Task<List<Mechanic>> GetAllMechanicsAsync();
        Task<List<MechanicWorkload>> GetMechanicWorkloadAsync();
        Task<Mechanic?> GetLeastBusyMechanicAsync();
    }
}