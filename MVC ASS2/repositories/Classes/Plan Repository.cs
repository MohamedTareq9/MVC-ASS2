using MVC_ASS2.Contexts;
using MVC_ASS2.Entites;
using MVC_ASS2.repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MVC_ASS2.repositories.Classes
{

    public class Plan_Repository : IplanRepository
    {
        private readonly GymDbContext _context;

        public Plan_Repository(GymDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct = default) => await _context.Plan.ToListAsync();
        public async Task<Plan> GetPlanById(int id, CancellationToken ct = default) => await _context.Plan.FindAsync(id,ct);
    }
}
