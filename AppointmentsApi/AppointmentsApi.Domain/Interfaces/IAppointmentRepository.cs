using AppointmentsApi.Domain.Entities;
using System.Linq.Expressions;

namespace AppointmentsApi.Domain.Interfaces;

public interface IAppointmentRepository
{
    Task<int> CountAsync(Expression<Func<AppointmentEntity, bool>> predicate, CancellationToken cancellationToken = default);
    Task<AppointmentEntity?> GetAsync(Expression<Func<AppointmentEntity, bool>> predicate, CancellationToken cancellationToken = default);
    Task<IEnumerable<AppointmentEntity>> GetAllAsync(
        Expression<Func<AppointmentEntity, bool>> predicate,
        int pageNumber = 0,
        int pageSize = 0,
        CancellationToken cancellationToken = default);
    Task AddAsync(AppointmentEntity entity, CancellationToken cancellationToken = default);
    Task AddRangeAsync(IEnumerable<AppointmentEntity> entities, CancellationToken cancellationToken = default);
    Task UpdateAsync(AppointmentEntity entity, CancellationToken cancellationToken = default);
    Task UpdateRangeAsync(IEnumerable<AppointmentEntity> entities, CancellationToken cancellationToken = default);
    Task RemoveAsync(AppointmentEntity entity, CancellationToken cancellationToken = default);
    Task RemoveRangeAsync(IEnumerable<AppointmentEntity> entities, CancellationToken cancellationToken = default);
}
