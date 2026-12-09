// <copyright file="AcademyErpEventNotificationHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.Academy.Missions;

/// <summary>
/// Feeds ERP events to the mission completion (Laravel "EvaluateMissionsOnDomainEvent"). A failure of the Academy never
/// reaches the business operation that raised the event.
/// </summary>
/// <param name="completer">The mission completion.</param>
/// <param name="logger">The logger.</param>
public sealed partial class AcademyErpEventNotificationHandler(AcademyMissionCompleter completer, ILogger<AcademyErpEventNotificationHandler> logger)
    : INotificationHandler<AcademyErpEventNotification>
{
    /// <inheritdoc/>
    public Task Handle(AcademyErpEventNotification notification, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(notification);
        return HandleCoreAsync(notification, cancellationToken);
    }

    [LoggerMessage(EventId = 11201, Level = LogLevel.Error, Message = "The Academy could not evaluate the event {EventName}")]
    private static partial void LogFailure(ILogger logger, Exception exception, string eventName);

    private async Task HandleCoreAsync(AcademyErpEventNotification notification, CancellationToken cancellationToken)
    {
        try
        {
            _ = await completer.CompleteAsync(notification, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            LogFailure(logger, exception, notification.EventName);
        }
    }
}
