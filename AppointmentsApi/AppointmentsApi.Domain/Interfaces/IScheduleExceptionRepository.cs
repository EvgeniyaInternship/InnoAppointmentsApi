using AppointmentsApi.Domain.Entities;
using System.Linq.Expressions;

namespace AppointmentsApi.Domain.Interfaces;

public interface IScheduleExceptionRepository
{
    Task<int> CountAsync(Expression<Func<ScheduleExceptionEntity, bool>> predicate, CancellationToken cancellationToken = default);
    Task<ScheduleExceptionEntity?> GetAsync(Expression<Func<ScheduleExceptionEntity, bool>> predicate, CancellationToken cancellationToken = default);
    Task<IEnumerable<ScheduleExceptionEntity>> GetAllAsync(
        Expression<Func<ScheduleExceptionEntity, bool>> predicate,
        int pageNumber = 0,
        int pageSize = 0,
        CancellationToken cancellationToken = default);
    Task AddAsync(ScheduleExceptionEntity entity, CancellationToken cancellationToken = default);
    Task AddRangeAsync(IEnumerable<ScheduleExceptionEntity> entities, CancellationToken cancellationToken = default);
    Task UpdateAsync(ScheduleExceptionEntity entity, CancellationToken cancellationToken = default);
    Task UpdateRangeAsync(IEnumerable<ScheduleExceptionEntity> entities, CancellationToken cancellationToken = default);
    Task RemoveAsync(ScheduleExceptionEntity entity, CancellationToken cancellationToken = default);
    Task RemoveRangeAsync(IEnumerable<ScheduleExceptionEntity> entities, CancellationToken cancellationToken = default);
}
