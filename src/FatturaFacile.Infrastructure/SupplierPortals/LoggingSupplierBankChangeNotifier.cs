// <copyright file="LoggingSupplierBankChangeNotifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SupplierPortals;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Infrastructure.SupplierPortals;

/// <summary>The stand-in without a mail server: records that a notice was due, without addresses or account numbers.</summary>
/// <param name="logger">The logger.</param>
public sealed partial class LoggingSupplierBankChangeNotifier(ILogger<LoggingSupplierBankChangeNotifier> logger) : ISupplierBankChangeNotifier
{
    /// <inheritdoc/>
    public Task NotifyAsync(SupplierBankChangeNotice notice, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(notice);
        Due(logger, notice.Kind, notice.RequestId, notice.SupplierId);
        return Task.CompletedTask;
    }

    [LoggerMessage(EventId = 2801, Level = LogLevel.Information, Message = "The {Kind} notice of bank change {RequestId} to supplier {SupplierId} is due; no mail transport is configured")]
    private static partial void Due(ILogger logger, SupplierBankChangeNoticeKind kind, Guid requestId, Guid supplierId);
}
