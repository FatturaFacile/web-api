// <copyright file="AcademyErpEventPublisher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using MediatR;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.Academy.Missions;

/// <summary>
/// Publishes an <see cref="AcademyErpEventNotification"/> for the active tenant. Without a tenant it does nothing; the
/// mission completion itself ignores tenants that are not Demo / Sandbox tenants, so production activity never advances
/// the Academy. A failure is logged and never reaches the business flow.
/// </summary>
/// <param name="publisher">The MediatR publisher.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="logger">The logger.</param>
public sealed partial class AcademyErpEventPublisher(
    IPublisher publisher,
    ITenantProvider tenantProvider,
    ICurrentUserService currentUser,
    ILogger<AcademyErpEventPublisher> logger)
    : IAcademyErpEventPublisher
{
    /// <inheritdoc/>
    public Task PublishAsync(string eventName, IReadOnlyDictionary<string, object?>? payload, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(eventName);
        return tenantProvider.TenantId is { } tenantId
            ? PublishCoreAsync(tenantId, eventName, payload, cancellationToken)
            : Task.CompletedTask;
    }

    [LoggerMessage(EventId = 11202, Level = LogLevel.Warning, Message = "The ERP event {EventName} could not be offered to the Academy")]
    private static partial void LogFailure(ILogger logger, Exception exception, string eventName);

    private async Task PublishCoreAsync(Guid tenantId, string eventName, IReadOnlyDictionary<string, object?>? payload, CancellationToken cancellationToken)
    {
        try
        {
            var body = new Dictionary<string, object?>(StringComparer.Ordinal);
            if (payload is not null)
            {
                foreach (var pair in payload)
                {
                    body[pair.Key] = pair.Value;
                }
            }

            body["tenant_id"] = tenantId;
            body["user_id"] = currentUser.UserId;
            var element = JsonSerializer.SerializeToElement(body);
            await publisher.Publish(new AcademyErpEventNotification(tenantId, eventName, element), cancellationToken).ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            LogFailure(logger, exception, eventName);
        }
    }
}
