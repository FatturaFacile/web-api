// <copyright file="LoggingVendorRatingNotifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SupplierPortals;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Infrastructure.SupplierPortals;

/// <summary>Records rating downgrades in the log when no mail server is configured.</summary>
/// <param name="logger">The logger.</param>
public sealed partial class LoggingVendorRatingNotifier(ILogger<LoggingVendorRatingNotifier> logger) : IVendorRatingNotifier
{
    /// <inheritdoc/>
    public Task NotifyAsync(VendorRatingDowngradeNotice notice, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(notice);
        Downgraded(logger, notice.SupplierId, notice.Tier);
        return Task.CompletedTask;
    }

    [LoggerMessage(EventId = 2811, Level = LogLevel.Information, Message = "Supplier {SupplierId} dropped to tier {Tier}; no mail server is configured")]
    private static partial void Downgraded(ILogger logger, Guid supplierId, string tier);
}
