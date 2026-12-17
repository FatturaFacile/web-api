// <copyright file="LoggingCmmsReorderNotifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Cmms.Reorders;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Infrastructure.Cmms;

/// <summary>Logs the reorder notifications until the server has an in-application notification store.</summary>
/// <param name="logger">The logger.</param>
public sealed partial class LoggingCmmsReorderNotifier(ILogger<LoggingCmmsReorderNotifier> logger) : ICmmsReorderNotifier
{
    /// <inheritdoc/>
    public Task NotifyAsync(CmmsReorderNotice notice, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(notice);
        LogReorder(logger, notice.Number, notice.ProductId, notice.Quantity, notice.OnHand, notice.Trigger);
        return Task.CompletedTask;
    }

    [LoggerMessage(EventId = 6200, Level = LogLevel.Information, Message = "Reorder request {Number} of product {ProductId}: {Quantity} to buy, {OnHand} on hand ({Trigger})")]
    private static partial void LogReorder(ILogger logger, string number, Guid productId, decimal quantity, decimal onHand, string trigger);
}
