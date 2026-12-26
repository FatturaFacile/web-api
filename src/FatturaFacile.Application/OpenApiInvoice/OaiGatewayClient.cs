// <copyright file="OaiGatewayClient.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>
/// Calls the API with the connection of the company and records every call. A record is saved at once, so it survives a
/// failed request: call the service before changing other entities.
/// </summary>
/// <param name="transport">The port.</param>
/// <param name="secrets">The secret protector.</param>
/// <param name="logs">The call log.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="logger">The logger.</param>
public sealed partial class OaiGatewayClient(
    IOpenApiInvoiceTransport transport,
    ISecretProtector secrets,
    IRepository<OaiApiLog> logs,
    IUnitOfWork unitOfWork,
    ILogger<OaiGatewayClient> logger)
{
    /// <summary>Builds the target of the company.</summary>
    /// <param name="setting">The settings.</param>
    /// <param name="requireEnabled">Whether the integration must be enabled.</param>
    /// <returns>The target.</returns>
    /// <exception cref="OaiException">No token is stored, or the integration is disabled.</exception>
    public OaiGatewayTarget Open(OaiSetting setting, bool requireEnabled = true)
    {
        ArgumentNullException.ThrowIfNull(setting);
#pragma warning disable IDE0046 // A nested conditional expression is not allowed either.
        if (string.IsNullOrEmpty(setting.ApiToken))
        {
            throw OaiErrors.TokenMissing();
        }

        return requireEnabled && !setting.IsEnabled
            ? throw OaiErrors.IntegrationDisabled()
            : new OaiGatewayTarget(setting.Environment, secrets.Unprotect(setting.ApiToken), setting.TimeoutSeconds);
#pragma warning restore IDE0046
    }

    /// <summary>Sends a call and records it; an error answer is returned.</summary>
    /// <param name="target">The target.</param>
    /// <param name="request">The call.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer.</returns>
    public Task<OaiGatewayReply> TrySendAsync(OaiGatewayTarget target, OaiGatewayRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(request);
        return TrySendCoreAsync(target, request, cancellationToken);
    }

    /// <summary>Sends a call, throwing on an error answer.</summary>
    /// <param name="target">The target.</param>
    /// <param name="request">The call.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The successful answer.</returns>
    /// <exception cref="OaiException">The service refused the call or was not reached.</exception>
    public Task<OaiGatewayReply> SendAsync(OaiGatewayTarget target, OaiGatewayRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(request);
        return SendCoreAsync(target, request, cancellationToken);
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "OpenAPI Invoice call {Method} {Path} failed with status {Status} after {Attempts} attempts in {DurationMs} ms")]
    private static partial void LogFailedCall(ILogger logger, string method, string path, int status, int attempts, int durationMs);

    private async Task<OaiGatewayReply> SendCoreAsync(OaiGatewayTarget target, OaiGatewayRequest request, CancellationToken cancellationToken)
    {
        var reply = await TrySendAsync(target, request, cancellationToken).ConfigureAwait(false);
        return reply.IsSuccess ? reply : throw OaiErrors.FromReply(reply);
    }

    private async Task<OaiGatewayReply> TrySendCoreAsync(OaiGatewayTarget target, OaiGatewayRequest request, CancellationToken cancellationToken)
    {
        var reply = await transport.SendAsync(target, request, cancellationToken).ConfigureAwait(false);
        if (!reply.IsSuccess)
        {
            LogFailedCall(logger, request.Method, request.LogPath, reply.Status, reply.Attempts, reply.DurationMs);
        }

        var summary = request.Body is null ? null : new JsonObject { ["body"] = OaiRedactor.Redact(request.Body) };
        await logs.AddAsync(
            new OaiApiLog
            {
                Method = request.Method,
                Path = request.LogPath,
                Environment = target.Environment,
                StatusCode = reply.Status == 0 ? null : reply.Status,
                Success = reply.IsSuccess,
                Attempts = reply.Attempts,
                DurationMs = reply.DurationMs,
                RequestSummaryJson = summary?.ToJsonString(),
                ResponseSummaryJson = OaiRedactor.Redact(reply.Body)?.ToJsonString(),
                ErrorMessage = reply.IsSuccess ? null : OaiText.Cut(reply.ErrorMessage, 400),
            },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return reply;
    }
}
