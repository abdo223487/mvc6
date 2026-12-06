using GymManagement.Contexts;
using GymManagement.Entities;
using GymManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagement.Repositories.Classes
{
    public class MemberRepository : GenericRepository<Member>, IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking().Include(m => m.MemberSubscriptions.Where(mp => mp.EndDate > now).OrderBy(mp => mp.StartDate).Take(1)).ThenInclude(mp => mp.Plan).FirstOrDefaultAsync(m => m.Id == memberId, ct);
        }

        public async Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return await _set.AsNoTracking().Where(m => m.Id == memberId).Select(m => m.Photo).FirstOrDefaultAsync(ct);
        }
    }
}
