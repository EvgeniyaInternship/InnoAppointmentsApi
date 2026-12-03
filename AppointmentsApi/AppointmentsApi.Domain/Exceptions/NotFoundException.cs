namespace AppointmentsApi.Domain.Exceptions;

public sealed class NotFoundException(string message) : AppException(message);
