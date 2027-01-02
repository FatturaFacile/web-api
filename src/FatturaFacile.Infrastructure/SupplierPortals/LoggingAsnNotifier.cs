// <copyright file="LoggingAsnNotifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SupplierPortals;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Infrastructure.SupplierPortals;

/// <summary>
/// Records that a shipment was announced when no mail server is configured.
/// </summary>
/// <param name="logger">The logger.</param>
public sealed partial class LoggingAsnNotifier(ILogger<LoggingAsnNotifier> logger) : IAsnNotifier
{
    /// <inheritdoc />
    public Task NotifyAsync(AsnNotice notice, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(notice);
        Noticed(logger, notice.AsnId);
        return Task.CompletedTask;
    }

    [LoggerMessage(EventId = 2823, Level = LogLevel.Information, Message = "Shipping notice {AsnId} was submitted; no mail server is configured")]
    private static partial void Noticed(ILogger logger, Guid asnId);
}
