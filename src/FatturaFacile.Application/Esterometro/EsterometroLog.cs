// <copyright file="EsterometroLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.Esterometro;

/// <summary>High-performance structured log messages of the self-invoices.</summary>
internal static partial class EsterometroLog
{
    /// <summary>Logs an envelope that could not be written after the channel answered.</summary>
    /// <param name="logger">The logger.</param>
    /// <param name="exception">The failure.</param>
    /// <param name="selfInvoiceId">The self-invoice.</param>
    [LoggerMessage(EventId = 8801, Level = LogLevel.Warning, Message = "The envelope of the self-invoice {SelfInvoiceId} could not be written")]
    public static partial void EnvelopeFailed(ILogger logger, Exception exception, Guid selfInvoiceId);
}
