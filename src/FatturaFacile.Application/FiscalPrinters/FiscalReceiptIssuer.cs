// <copyright file="FiscalReceiptIssuer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalPrinters;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>
/// Records a document as "Pending" with its client key, then hands it to the device, then writes the answer. A document is marked "Failed"
/// (and may be issued again) only when it certainly did not print; when the outcome is unknown it stays "Pending" until it is confirmed.
/// </summary>
/// <param name="emissions">The documents.</param>
/// <param name="devices">The devices.</param>
/// <param name="gateway">The device gateway.</param>
/// <param name="day">The open day.</param>
/// <param name="currentUser">The user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class FiscalReceiptIssuer(
    IRepository<FiscalReceiptEmission> emissions,
    IRepository<FiscalPrinterDevice> devices,
    FiscalDeviceGateway gateway,
    FiscalOpenDay day,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    private const string UnknownPrefix = "unknown: ";
    private const int MaxResponseLength = 2000;
    private const int NumberingAttempts = 5;
    private static readonly string[] Blocking = [FiscalDeviceStatuses.ZClosureRequired, FiscalDeviceStatuses.PaperOut, FiscalDeviceStatuses.Error];

    /// <summary>Returns the document already issued under a key, so a retry never prints twice.</summary>
    /// <param name="key">The client key.</param>
    /// <param name="matches">Whether the stored document is the one the request describes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The document, or null when nothing may have printed under the key.</returns>
    /// <exception cref="FieldRuleViolationException">A fiscal rule is broken or the printer failed.</exception>
    /// <exception cref="ConflictException">The document is being printed.</exception>
    public Task<FiscalReceiptEmission?> ReplayAsync(string key, Func<FiscalReceiptEmission, bool> matches, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(matches);
        return FindAsync(key, matches, cancellationToken);
    }

    /// <summary>Records and prints a document.</summary>
    /// <param name="device">The device, loaded before the guard so that concurrent issues conflict.</param>
    /// <param name="draft">The draft.</param>
    /// <param name="key">The client key.</param>
    /// <param name="guard">Checks run before the document is recorded.</param>
    /// <param name="decorate">Fills the reversal attributes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The document.</returns>
    /// <exception cref="FieldRuleViolationException">A fiscal rule is broken or the printer failed.</exception>
    public Task<FiscalReceiptEmission> IssueAsync(
        FiscalPrinterDevice device,
        ReceiptDraft draft,
        string key,
        Func<CancellationToken, Task> guard,
        Action<FiscalReceiptEmission>? decorate,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(device);
        ArgumentNullException.ThrowIfNull(draft);
        ArgumentNullException.ThrowIfNull(guard);
        return RecordAndSendAsync(device, draft, key, guard, decorate, cancellationToken);
    }

    /// <summary>Records what the printer did with a pending document.</summary>
    /// <param name="emissionId">The document.</param>
    /// <param name="rawResponse">The answer of the printer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The confirmed document.</returns>
    public Task<FiscalReceiptEmission> ConfirmAsync(Guid emissionId, string rawResponse, CancellationToken cancellationToken) =>
        ApplyAsync(emissionId, FiscalDeviceGateway.Bridge, rawResponse, cancellationToken);

    private static FieldRuleViolationException OutcomeUnknown() =>
        FiscalRule.Broken("fiscal_device_id", "device_outcome_unknown", "The device may have printed the document. Check the printer and confirm the pending receipt.");

    private static string Truncate(string value) => value.Length <= MaxResponseLength ? value : value[..MaxResponseLength];

    private async Task<FiscalReceiptEmission?> FindAsync(string key, Func<FiscalReceiptEmission, bool> matches, CancellationToken cancellationToken)
    {
        var found = await emissions.ListAsync(e => e.IdempotencyKey == key && e.TransmissionStatus != FiscalTransmissionStatuses.Failed, cancellationToken).ConfigureAwait(false);
        if (found.Count == 0)
        {
            return null;
        }

        var emission = found[0];
        if (!matches(emission))
        {
            throw FiscalRule.Broken("idempotency_key", "idempotency_key_reused", "The idempotency key was already used for a different document.");
        }

        if (!string.Equals(emission.TransmissionStatus, FiscalTransmissionStatuses.Pending, StringComparison.Ordinal))
        {
            return emission;
        }

        if (emission.RawDeviceResponse?.StartsWith(UnknownPrefix, StringComparison.Ordinal) == true)
        {
            throw OutcomeUnknown();
        }

        var device = await devices.GetByIdAsync(emission.FiscalDeviceId, cancellationToken).ConfigureAwait(false);
        return device is not null && string.Equals(gateway.Mode(device), FiscalDeviceGateway.Bridge, StringComparison.Ordinal)
            ? emission
            : throw new ConflictException("fiscal_receipt_in_progress", "The document is being printed.");
    }

    private async Task<FiscalReceiptEmission> RecordAndSendAsync(
        FiscalPrinterDevice device,
        ReceiptDraft draft,
        string key,
        Func<CancellationToken, Task> guard,
        Action<FiscalReceiptEmission>? decorate,
        CancellationToken cancellationToken)
    {
        if (Blocking.Contains(device.Status, StringComparer.Ordinal))
        {
            throw FiscalRule.Broken("fiscal_device_id", "device_not_ready", "The printer cannot print now: check its status first.", ("status", device.Status));
        }

        await guard(cancellationToken).ConfigureAwait(false);
        var prepared = FiscalComplianceRules.Prepare(draft, device);
        var emission = new FiscalReceiptEmission
        {
            PosOrderId = draft.PosOrderId,
            FiscalDeviceId = device.Id,
            DocumentType = draft.DocumentType,
            LotteryCode = prepared.LotteryCode,
            CustomerTaxIdForInvoice = prepared.CustomerTaxId,
            CashAmount = prepared.CashAmount,
            ElectronicAmount = prepared.ElectronicAmount,
            CashRoundingDelta = prepared.CashRoundingDelta,
            TotalAmount = prepared.TotalAmount,
            VatBreakdownJson = FiscalJson.Write(prepared.VatBreakdown),
            LinesJson = FiscalJson.Write(draft.Lines),
            RawRequestPayload = gateway.Builder(device).BuildReceipt(prepared, device),
            IdempotencyKey = key,
            IssuedByUserId = currentUser.UserId,
        };
        decorate?.Invoke(emission);
        await emissions.AddAsync(emission, cancellationToken).ConfigureAwait(false);
        device.LastIssuedAt = clock.UtcNow;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        // From here the printer may act: a client that gives up must not leave the outcome unrecorded.
        return await SendAsync(emission, device, CancellationToken.None).ConfigureAwait(false);
    }

    private async Task<FiscalReceiptEmission> SendAsync(FiscalReceiptEmission emission, FiscalPrinterDevice device, CancellationToken cancellationToken)
    {
        var mode = gateway.Mode(device);
        if (string.Equals(mode, FiscalDeviceGateway.Bridge, StringComparison.Ordinal))
        {
            return emission;
        }

        string response;
        if (string.Equals(mode, FiscalDeviceGateway.Simulated, StringComparison.Ordinal))
        {
            var number = await day.ZNumberAsync(device.Id, cancellationToken).ConfigureAwait(false);
            var progressive = await day.NextProgressiveAsync(device.Id, number, cancellationToken).ConfigureAwait(false);
            response = gateway.Builder(device).SimulateReceiptResponse(number, progressive);
        }
        else
        {
            try
            {
                response = await gateway.ExchangeAsync(device, "receipt", emission.RawRequestPayload!, cancellationToken).ConfigureAwait(false);
            }
            catch (FiscalDeviceUnreachableException exception)
            {
                if (exception.MayHaveReached)
                {
                    emission.RawDeviceResponse = Truncate(UnknownPrefix + exception.Message);
                }
                else
                {
                    emission.TransmissionStatus = FiscalTransmissionStatuses.Failed;
                    emission.RawDeviceResponse = Truncate(exception.Message);
                }

                device.Status = FiscalDeviceStatuses.Offline;
                _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
                throw exception.MayHaveReached
                    ? OutcomeUnknown()
                    : FiscalRule.Broken("fiscal_device_id", "device_unreachable", "The printer did not answer.", ("message", exception.Message));
            }
        }

        return await ApplyAsync(emission.Id, mode, response, cancellationToken).ConfigureAwait(false);
    }

    private async Task<FiscalReceiptEmission> ApplyAsync(Guid emissionId, string mode, string response, CancellationToken cancellationToken)
    {
        var attempt = 1;
        while (true)
        {
            try
            {
                return await ApplyOnceAsync(emissionId, mode, response, cancellationToken).ConfigureAwait(false);
            }
            catch (ConflictException) when (attempt < NumberingAttempts)
            {
                // Another document of the device was numbered at the same time; nothing is printed again, only the numbering is retried.
                unitOfWork.DiscardChanges();
                attempt++;
            }
        }
    }

    private async Task<FiscalReceiptEmission> ApplyOnceAsync(Guid emissionId, string mode, string response, CancellationToken cancellationToken)
    {
        var emission = await emissions.GetByIdAsync(emissionId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(FiscalReceiptEmission), emissionId);
        if (!string.Equals(emission.TransmissionStatus, FiscalTransmissionStatuses.Pending, StringComparison.Ordinal))
        {
            throw FiscalRule.Broken("emission", "emission_not_pending", "The receipt is not waiting for the local bridge.");
        }

        var device = await devices.GetByIdAsync(emission.FiscalDeviceId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(FiscalPrinterDevice), emission.FiscalDeviceId);
        var result = gateway.Builder(device).ParseReceiptResponse(response);
        var bridge = string.Equals(mode, FiscalDeviceGateway.Bridge, StringComparison.Ordinal);
        if (!result.Understood)
        {
            if (bridge)
            {
                throw FiscalRule.Broken("raw_device_response", "device_response_invalid", "The answer of the device cannot be read.");
            }

            emission.RawDeviceResponse = Truncate(UnknownPrefix + response);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            throw OutcomeUnknown();
        }

        emission.RawDeviceResponse = response;
        device.LastIssuedAt = clock.UtcNow;
        if (!result.Accepted)
        {
            emission.TransmissionStatus = FiscalTransmissionStatuses.Failed;
            device.Status = FiscalDeviceStatuses.Error;
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            throw FiscalRule.Broken("fiscal_device_id", "device_rejected", "The device refused the document.", ("message", result.Message));
        }

        var simulated = string.Equals(mode, FiscalDeviceGateway.Simulated, StringComparison.Ordinal);
        if (simulated || result.ProgressiveNumber is null || result.ZClosureNumber is null)
        {
            var number = await day.ZNumberAsync(device.Id, cancellationToken).ConfigureAwait(false);
            emission.ZClosureNumber = number;
            emission.ReceiptProgressiveNumber = await day.NextProgressiveAsync(device.Id, number, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            emission.ZClosureNumber = result.ZClosureNumber;
            emission.ReceiptProgressiveNumber = result.ProgressiveNumber;
        }

        emission.TransmissionStatus = simulated ? FiscalTransmissionStatuses.Simulated : FiscalTransmissionStatuses.Sent;
        emission.EmittedAt = clock.UtcNow;
        device.Status = FiscalDeviceStatuses.Online;
        device.LastPingAt = clock.UtcNow;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return emission;
    }
}
