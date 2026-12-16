namespace Application.Abstractions.Messaging;

/// <summary>
/// Marcador opcional para notificações publicadas via <see cref="IPublisher"/>.
/// Eventos de domínio não precisam implementá-lo: o publish resolve os
/// handlers pelo tipo concreto do objeto publicado.
/// </summary>
public interface INotification
{
}
