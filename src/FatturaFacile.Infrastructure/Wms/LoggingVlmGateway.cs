// <copyright file="LoggingVlmGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Vlm;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Infrastructure.Wms;

/// <summary>
/// The vertical lift transport that ships with the API: it talks to no hardware. A request is accepted when the lift has a gateway
/// endpoint and is only logged (the callback of the gateway, or an operator through the API, closes it); a lift without an endpoint
/// behaves like an unreachable gateway. The real Modula, Kardex and Haenel transports plug in behind <see cref="IVlmGateway"/>.
/// The gateway token is never logged.
/// </summary>
/// <param name="logger">The logger.</param>
public sealed partial class LoggingVlmGateway(ILogger<LoggingVlmGateway> logger) : IVlmGateway
{
    /// <summary>The text of the error of a lift that has no gateway endpoint.</summary>
    public const string NoEndpointText = "The lift has no gateway endpoint.";

    /// <inheritdoc />
    public Task<VlmDispatchResult> DispatchAsync(VlmGatewayCall call, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(call);
        RequireEndpoint(call.Target);
        LogDispatch(logger, call.Target.Vendor, call.Target.DeviceId, call.RequestType, call.TrayCode, call.Bay, call.CorrelationId);
        return Task.FromResult(new VlmDispatchResult(Accepted: true, "LOG-" + call.CorrelationId, Error: null, ResponseJson: null));
    }

    /// <inheritdoc />
    public Task<VlmStatusResult> StatusAsync(VlmGatewayCall call, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(call);
        RequireEndpoint(call.Target);
        LogStatus(logger, call.Target.Vendor, call.Target.DeviceId, call.CorrelationId);
        return Task.FromResult(new VlmStatusResult(call.Status, Quantity: null, Error: null, ResponseJson: null));
    }

    /// <inheritdoc />
    public Task<bool> CancelAsync(VlmGatewayCall call, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(call);
        RequireEndpoint(call.Target);
        LogCancel(logger, call.Target.Vendor, call.Target.DeviceId, call.CorrelationId);
        return Task.FromResult(true);
    }

    /// <inheritdoc />
    public Task<bool> PingAsync(VlmGatewayTarget target, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(target);
        RequireEndpoint(target);
        LogPing(logger, target.Vendor, target.DeviceId);
        return Task.FromResult(true);
    }

    private static void RequireEndpoint(VlmGatewayTarget target)
    {
        if (string.IsNullOrWhiteSpace(target.EndpointUrl))
        {
            throw new VlmGatewayException(NoEndpointText);
        }
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "VLM {Vendor} lift {DeviceId}: {RequestType} of tray {TrayCode} to bay {Bay} (request {CorrelationId}) logged, not sent to any hardware.")]
    private static partial void LogDispatch(ILogger logger, string vendor, Guid deviceId, string requestType, string trayCode, int bay, string correlationId);

    [LoggerMessage(Level = LogLevel.Information, Message = "VLM {Vendor} lift {DeviceId}: status of request {CorrelationId} asked, the logging transport knows only what it was told.")]
    private static partial void LogStatus(ILogger logger, string vendor, Guid deviceId, string correlationId);

    [LoggerMessage(Level = LogLevel.Information, Message = "VLM {Vendor} lift {DeviceId}: request {CorrelationId} withdrawn (logged only).")]
    private static partial void LogCancel(ILogger logger, string vendor, Guid deviceId, string correlationId);

    [LoggerMessage(Level = LogLevel.Information, Message = "VLM {Vendor} lift {DeviceId}: ping logged, not sent to any hardware.")]
    private static partial void LogPing(ILogger logger, string vendor, Guid deviceId);
}
