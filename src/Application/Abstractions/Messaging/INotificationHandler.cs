namespace Application.Abstractions.Messaging;

/// <summary>
/// Handler de uma notificação ou evento de domínio. Pode haver zero, um ou
/// vários handlers para o mesmo tipo; eles rodam em sequência, na ordem de
/// registro, e a exceção de um interrompe os seguintes e propaga para quem
/// publicou (o Outbox depende disso para agendar o retry).
/// </summary>
public interface INotificationHandler<in TNotification>
    where TNotification : notnull
{
    Task Handle(TNotification notification, CancellationToken cancellationToken);
}
