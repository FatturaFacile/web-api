// <copyright file="ReceiveTerminalCallbackCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalPrinters;
using FatturaFacile.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>
/// Handles <see cref="ReceiveTerminalCallbackCommand"/>. No tenant is active: the payment is found across tenants by its unguessable id, the
/// signature is checked against the secret of the device of the same tenant before anything is parsed, and only then the tenant is set. An unknown
/// payment, a device without a secret and a bad signature answer alike. A completed payment never changes, so a replay does nothing.
/// </summary>
/// <param name="foreignTransactions">The cross-tenant reader of the payments.</param>
/// <param name="foreignDevices">The cross-tenant reader of the devices.</param>
/// <param name="transactions">The payments.</param>
/// <param name="gateway">Reads the driver credentials.</param>
/// <param name="terminals">The terminal service.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="options">The settings.</param>
/// <param name="clock">The clock.</param>
public sealed class ReceiveTerminalCallbackCommandHandler(
    ICrossTenantReader<PaymentTerminalTransaction> foreignTransactions,
    ICrossTenantReader<FiscalPrinterDevice> foreignDevices,
    IRepository<PaymentTerminalTransaction> transactions,
    FiscalDeviceGateway gateway,
    PaymentTerminalService terminals,
    ITenantProvider tenants,
    IOptions<FiscalPrinterOptions> options,
    IDateTimeProvider clock) : IRequestHandler<ReceiveTerminalCallbackCommand, TerminalCallbackResultDto>
{
    private const int MaxRaw = 4000;

    /// <inheritdoc/>
    public Task<TerminalCallbackResultDto> Handle(ReceiveTerminalCallbackCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static UnauthenticatedException InvalidSignature() => new("fiscal_callback_signature_invalid", "The signature of the callback is not valid.");

    private static TerminalOutcome Parse(ReadOnlyMemory<byte> body)
    {
        JsonObject? payload;
        try
        {
            payload = JsonNode.Parse(body.Span, documentOptions: new JsonDocumentOptions { AllowDuplicateProperties = false }) as JsonObject;
        }
        catch (JsonException)
        {
            payload = null;
        }

        string? Value(string name, int length)
        {
            var text = payload?[name] is JsonValue value && value.TryGetValue<string>(out var found) ? found : string.Empty;
            return text.Length > 0 && text.Length <= length ? text : null;
        }

        var status = Value("status", 20);
        if (status is null || string.Equals(status, TerminalTransactionStatuses.Initiated, StringComparison.Ordinal) || !TerminalTransactionStatuses.All.Contains(status, StringComparer.Ordinal))
        {
            throw FiscalRule.Broken("status", "callback_status_invalid", "The status of the callback is not valid.");
        }

        var raw = System.Text.Encoding.UTF8.GetString(body.Span);
        return new TerminalOutcome(status)
        {
            TerminalReferenceId = Value("terminal_reference_id", 100),
            AuthorizationCode = Value("authorization_code", 40),
            MaskedPan = CardNumberMask.Of(Value("masked_pan", 25)),
            CardBrand = Value("card_brand", 30),

            // The body may carry the full card number: it is kept only when it does not.
            RawResponse = payload!.ContainsKey("masked_pan") ? null : raw[..Math.Min(raw.Length, MaxRaw)],
        };
    }

    private async Task<TerminalCallbackResultDto> HandleCoreAsync(ReceiveTerminalCallbackCommand request, CancellationToken cancellationToken)
    {
        var id = request.Id;
        var found = (await foreignTransactions.ListAsync(t => t.Id == id, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (found is not { IsDeleted: false, TenantId: { } tenant })
        {
            throw InvalidSignature();
        }

        var deviceId = found.FiscalDeviceId;
        var device = (await foreignDevices.ListAsync(d => d.Id == deviceId && d.TenantId == tenant, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (device is null || !gateway.Settings(device).TryGetValue("webhook_secret", out var secret) || !TerminalCallbackSignature.IsGenuine(secret, request, clock.UtcNow, options.Value.CallbackToleranceSeconds))
        {
            throw InvalidSignature();
        }

        var outcome = Parse(request.Body);
        tenants.SetTenant(tenant);
        var transaction = await transactions.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PaymentTerminalTransaction), id);
        await terminals.ApplyAsync(transaction, outcome, cancellationToken).ConfigureAwait(false);
        return new TerminalCallbackResultDto(transaction.Id, transaction.Status);
    }
}
