// <copyright file="ItalianVatBridgeLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.ItalianVat.Bridge;

/// <summary>
/// The log messages of the register bridge.
/// </summary>
public static partial class ItalianVatBridgeLog
{
    /// <summary>
    /// Records that a group could not be saved.
    /// </summary>
    /// <param name="logger">The logger.</param>
    /// <param name="sourceId">The source record.</param>
    /// <param name="exception">The failure.</param>
    [LoggerMessage(Level = LogLevel.Error, Message = "The corrispettivi record {SourceId} could not be saved in the receipts register.")]
    public static partial void RecordFailed(ILogger logger, Guid sourceId, Exception exception);
}
