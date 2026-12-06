// <copyright file="BehaviorLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.Behaviors;

/// <summary>
/// High-performance structured log messages of the MediatR pipeline behaviors.
/// </summary>
internal static partial class BehaviorLog
{
    /// <summary>
    /// Logs a handled request.
    /// </summary>
    /// <param name="logger">The logger.</param>
    /// <param name="requestName">The request type name.</param>
    /// <param name="elapsedMilliseconds">The elapsed time.</param>
    [LoggerMessage(EventId = 1000, Level = LogLevel.Information, Message = "Handled {RequestName} in {ElapsedMilliseconds:0.0} ms")]
    public static partial void RequestHandled(ILogger logger, string requestName, double elapsedMilliseconds);

    /// <summary>
    /// Logs a request whose handling failed.
    /// </summary>
    /// <param name="logger">The logger.</param>
    /// <param name="requestName">The request type name.</param>
    /// <param name="elapsedMilliseconds">The elapsed time.</param>
    [LoggerMessage(EventId = 1001, Level = LogLevel.Warning, Message = "Request {RequestName} failed after {ElapsedMilliseconds:0.0} ms")]
    public static partial void RequestFailed(ILogger logger, string requestName, double elapsedMilliseconds);

    /// <summary>
    /// Logs a request rejected by validation.
    /// </summary>
    /// <param name="logger">The logger.</param>
    /// <param name="requestName">The request type name.</param>
    /// <param name="errorCount">The number of invalid fields.</param>
    [LoggerMessage(EventId = 1002, Level = LogLevel.Information, Message = "Request {RequestName} rejected by validation with {ErrorCount} invalid field(s)")]
    public static partial void ValidationFailed(ILogger logger, string requestName, int errorCount);

    /// <summary>
    /// Logs the replay of a stored idempotent response.
    /// </summary>
    /// <param name="logger">The logger.</param>
    /// <param name="requestName">The request type name.</param>
    [LoggerMessage(EventId = 1003, Level = LogLevel.Information, Message = "Replayed the stored response of idempotent request {RequestName}")]
    public static partial void IdempotentReplay(ILogger logger, string requestName);
}
