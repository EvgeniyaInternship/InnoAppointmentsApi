using AppointmentsApi.Domain.Entities;
using System.Linq.Expressions;

namespace AppointmentsApi.Domain.Interfaces;

public interface IDoctorWorkingHoursRepository
{
    Task<int> CountAsync(Expression<Func<DoctorWorkingHoursEntity, bool>> predicate, CancellationToken cancellationToken = default);
    Task<DoctorWorkingHoursEntity?> GetAsync(Expression<Func<DoctorWorkingHoursEntity, bool>> predicate, CancellationToken cancellationToken = default);
    Task<IEnumerable<DoctorWorkingHoursEntity>> GetAllAsync(
        Expression<Func<DoctorWorkingHoursEntity, bool>> predicate,
        int pageNumber = 0,
        int pageSize = 0,
        CancellationToken cancellationToken = default);
    Task AddAsync(DoctorWorkingHoursEntity entity, CancellationToken cancellationToken = default);
    Task AddRangeAsync(IEnumerable<DoctorWorkingHoursEntity> entities, CancellationToken cancellationToken = default);
    Task UpdateAsync(DoctorWorkingHoursEntity entity, CancellationToken cancellationToken = default);
    Task UpdateRangeAsync(IEnumerable<DoctorWorkingHoursEntity> entities, CancellationToken cancellationToken = default);
    Task RemoveAsync(DoctorWorkingHoursEntity entity, CancellationToken cancellationToken = default);
    Task RemoveRangeAsync(IEnumerable<DoctorWorkingHoursEntity> entities, CancellationToken cancellationToken = default);
}
