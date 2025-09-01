using MediatR;

namespace Celuweb.ERPCloud.SharedKernel.Common;

/// <summary>
/// Interfaz base para eventos de dominio que pueden ser manejados por todos los módulos
/// </summary>
public interface IDomainEvent : INotification
{
    DateTime OccurredOn { get; }
}
