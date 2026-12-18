// <copyright file="LoggingProjectEvmAlertNotifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Evm;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Infrastructure.ProjectManagement;

/// <summary>Logs the earned value threshold alerts until the server has an in-application notification store.</summary>
/// <param name="logger">The logger.</param>
public sealed partial class LoggingProjectEvmAlertNotifier(ILogger<LoggingProjectEvmAlertNotifier> logger) : IProjectEvmAlertNotifier
{
    /// <inheritdoc/>
    public Task NotifyAsync(ProjectEvmAlert alert, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(alert);
        LogAlert(logger, alert.ProjectNumber, alert.WbsLabel ?? "project", alert.Metric, alert.Value, alert.Threshold, alert.Severity);
        return Task.CompletedTask;
    }

    [LoggerMessage(EventId = 8158, Level = LogLevel.Warning, Message = "Project {ProjectNumber} ({Node}): {Metric} is {Value} against the threshold {Threshold} ({Severity})")]
    private static partial void LogAlert(ILogger logger, string projectNumber, string node, string metric, decimal value, decimal threshold, string severity);
}
