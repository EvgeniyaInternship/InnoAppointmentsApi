using AppointmentsApi.Domain.Entities;
using System.Linq.Expressions;

namespace AppointmentsApi.Domain.Interfaces;

public interface IAppointmentResultRepository
{
    Task<int> CountAsync(Expression<Func<AppointmentResultEntity, bool>> predicate, CancellationToken cancellationToken = default);
    Task<AppointmentResultEntity?> GetAsync(Expression<Func<AppointmentResultEntity, bool>> predicate, CancellationToken cancellationToken = default);
    Task<IEnumerable<AppointmentResultEntity>> GetAllAsync(
        Expression<Func<AppointmentResultEntity, bool>> predicate,
        int pageNumber = 0,
        int pageSize = 0,
        CancellationToken cancellationToken = default);
    Task AddAsync(AppointmentResultEntity entity, CancellationToken cancellationToken = default);
    Task AddRangeAsync(IEnumerable<AppointmentResultEntity> entities, CancellationToken cancellationToken = default);
    Task UpdateAsync(AppointmentResultEntity entity, CancellationToken cancellationToken = default);
    Task UpdateRangeAsync(IEnumerable<AppointmentResultEntity> entities, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<Guid>> ListAppointmentIdsAsync(
        IReadOnlyCollection<Guid> appointmentIds,
        CancellationToken cancellationToken = default);
    Task RemoveAsync(AppointmentResultEntity entity, CancellationToken cancellationToken = default);
    Task RemoveRangeAsync(IEnumerable<AppointmentResultEntity> entities, CancellationToken cancellationToken = default);
}
