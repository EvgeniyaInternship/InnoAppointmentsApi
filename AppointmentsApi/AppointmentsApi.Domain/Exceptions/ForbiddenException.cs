namespace AppointmentsApi.Domain.Exceptions;

public sealed class ForbiddenException(string message) : AppException(message);
