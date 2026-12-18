using MVC_ASS2.Entites;

namespace MVC_ASS2.repositories.Interfaces
{
    public interface IplanRepository
    {
        Task <IEnumerable<Plan>>GetAllPlansAsync(CancellationToken ct= default);
        Task<Plan> GetPlanById(int id, CancellationToken ct = default);


    }
}
