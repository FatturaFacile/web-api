// <copyright file="SandboxPagoPaGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.PagoPa.Gateways;

namespace FatturaFacile.Infrastructure.PagoPa;

/// <summary>
/// A deterministic simulator of the PagoPA services for development and tests: no outbound call is made.
/// </summary>
/// <remarks>
/// GPD refuses a position whose debtor name contains "reject". The App IO refuses a fiscal code that ends with "X".
/// Anything else is accepted, and the identifiers are derived from the request.
/// </remarks>
/// <param name="timeProvider">The clock; the system clock when omitted.</param>
public sealed class SandboxPagoPaGateway(TimeProvider? timeProvider = null) : IPagoPaGateway
{
    /// <summary>The marker in the name of a debtor that GPD refuses.</summary>
    public const string RejectedDebtor = "reject";

    private const int LatencyMs = 8;
    private const int IdentifierLength = 16;

    private readonly TimeProvider clock = timeProvider ?? TimeProvider.System;

    /// <inheritdoc/>
    public Task<PagoPaConnectionResult> TestConnectionAsync(PagoPaGatewayTarget target, CancellationToken cancellationToken) =>
        Task.FromResult(new PagoPaConnectionResult(Reachable: true, Authenticated: true, LatencyMs, "Sandbox simulator ready", "sandbox"));

    /// <inheritdoc/>
    public Task<PagoPaPublishReceipt> PublishAsync(PagoPaGatewayTarget target, PagoPaPublishRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return request.DebtorName.Contains(RejectedDebtor, StringComparison.OrdinalIgnoreCase)
            ? throw new PagoPaGatewayException("The sandbox refused the debt position.", gatewayStatus: 422, "debtor_rejected")
            : Task.FromResult(new PagoPaPublishReceipt("SBX-" + Hash(request.Iupd), clock.GetUtcNow().UtcDateTime));
    }

    /// <inheritdoc/>
    public Task CancelAsync(PagoPaGatewayTarget target, string creditorFiscalCode, string iupd, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(iupd);
        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public Task<PagoPaAppIoReceipt> NotifyAppIoAsync(PagoPaGatewayTarget target, PagoPaAppIoMessage message, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(message);
        return message.FiscalCode.Length > 0 && message.FiscalCode[^1] == 'X'
            ? throw new PagoPaGatewayException("The sandbox does not know the recipient.", gatewayStatus: 404, "recipient_not_found")
            : Task.FromResult(new PagoPaAppIoReceipt("SBX-IO-" + Hash(message.NoticeNumber), clock.GetUtcNow().UtcDateTime));
    }

    private static string Hash(string seed) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(seed)))[..IdentifierLength];
}
