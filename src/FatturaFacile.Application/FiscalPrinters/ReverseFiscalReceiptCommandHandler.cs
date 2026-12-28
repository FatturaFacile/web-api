// <copyright file="ReverseFiscalReceiptCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalPrinters;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>
/// Handles <see cref="ReverseFiscalReceiptCommand"/>. A receipt is voided once and, in Italy, only while its day is open; returns add up to at
/// most its total and are refunded through the tender of the original.
/// </summary>
/// <param name="devices">The devices.</param>
/// <param name="emissions">The documents.</param>
/// <param name="day">The open day.</param>
/// <param name="issuer">The issuer.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ReverseFiscalReceiptCommandHandler(
    IRepository<FiscalPrinterDevice> devices,
    IRepository<FiscalReceiptEmission> emissions,
    FiscalOpenDay day,
    FiscalReceiptIssuer issuer,
    FiscalReceiptPresenter presenter) : IRequestHandler<ReverseFiscalReceiptCommand, FiscalReceiptDto>
{
    /// <inheritdoc/>
    public Task<FiscalReceiptDto> Handle(ReverseFiscalReceiptCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static ReceiptDraft Draft(ReverseFiscalReceiptCommand request, FiscalReceiptEmission original, FiscalPrinterDevice device)
    {
        var whole = string.Equals(request.DocumentType, FiscalDocumentTypes.VoidReceipt, StringComparison.Ordinal) || request.Lines is not { Count: > 0 };
        var lines = LinesOf(request, original, whole);
        var total = lines.Sum(l => l.Gross());

        // The refund goes back the way the money came, from the cash share before rounding.
        var exactCash = original.CashAmount - original.CashRoundingDelta;
        var cash = original.TotalAmount == 0m ? 0m : Math.Round(total * exactCash / original.TotalAmount, 2, MidpointRounding.AwayFromZero);
        return new ReceiptDraft(request.DocumentType, lines)
        {
            CashAmount = cash,
            ElectronicAmount = total - cash,
            PosOrderId = original.PosOrderId,
            Original = new OriginalReceiptReference(original.Id, device.MatricolaRt, DateOf(original, device), original.ZClosureNumber, original.ReceiptProgressiveNumber),
        };
    }

    private static DateOnly? DateOf(FiscalReceiptEmission original, FiscalPrinterDevice device) =>
        original.EmittedAt is { } at ? FiscalBusinessDay.Of(at, device.CountryCode) : null;

    private static List<ReceiptLine> LinesOf(ReverseFiscalReceiptCommand request, FiscalReceiptEmission original, bool whole) =>
        whole ? FiscalJson.Read<List<ReceiptLine>>(original.LinesJson) ?? [] : [.. request.Lines!.Select(l => l.ToLine())];

    private async Task<FiscalReceiptDto> HandleCoreAsync(ReverseFiscalReceiptCommand request, CancellationToken cancellationToken)
    {
        var original = await emissions.GetByIdAsync(request.OriginalId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(FiscalReceiptEmission), request.OriginalId);
        var key = request.IdempotencyKey!.Trim();
        var replay = await issuer.ReplayAsync(
            key,
            e => e.OriginalEmissionId == original.Id && string.Equals(e.DocumentType, request.DocumentType, StringComparison.Ordinal),
            cancellationToken).ConfigureAwait(false);
        if (replay is not null)
        {
            return await presenter.DetailAsync(replay, cancellationToken).ConfigureAwait(false);
        }

        if (!string.Equals(original.DocumentType, FiscalDocumentTypes.SaleReceipt, StringComparison.Ordinal)
            || original.TransmissionStatus is not (FiscalTransmissionStatuses.Sent or FiscalTransmissionStatuses.Simulated))
        {
            throw FiscalRule.Broken("original_emission_id", "original_not_issued_sale", "Only an issued sale receipt can be voided or returned.");
        }

        var device = await devices.GetByIdAsync(original.FiscalDeviceId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(FiscalPrinterDevice), original.FiscalDeviceId);
        var draft = Draft(request, original, device);
        var emission = await issuer.IssueAsync(
            device,
            draft,
            key,
            token => GuardAsync(device, original, draft, token),
            reversal =>
            {
                reversal.OriginalEmissionId = original.Id;
                reversal.OriginalMatricolaRt = device.MatricolaRt;
                reversal.OriginalEmissionDate = DateOf(original, device);
                reversal.OriginalZClosureNumber = original.ZClosureNumber;
                reversal.OriginalReceiptNumber = original.ReceiptProgressiveNumber;
                reversal.VoidReason = request.Reason;
            },
            cancellationToken).ConfigureAwait(false);
        return await presenter.DetailAsync(emission, CancellationToken.None).ConfigureAwait(false);
    }

    private async Task GuardAsync(FiscalPrinterDevice device, FiscalReceiptEmission original, ReceiptDraft draft, CancellationToken cancellationToken)
    {
        var reversals = await emissions.ListAsync(
            e => e.OriginalEmissionId == original.Id && e.TransmissionStatus != FiscalTransmissionStatuses.Failed,
            cancellationToken).ConfigureAwait(false);
        if (reversals.Any(r => string.Equals(r.DocumentType, FiscalDocumentTypes.VoidReceipt, StringComparison.Ordinal)))
        {
            throw FiscalRule.Broken("original_emission_id", "already_voided", "The receipt was already voided.");
        }

        if (string.Equals(draft.DocumentType, FiscalDocumentTypes.VoidReceipt, StringComparison.Ordinal))
        {
            if (reversals.Count > 0)
            {
                throw FiscalRule.Broken("original_emission_id", "void_after_return", "The receipt has returns: it can no longer be voided.");
            }

            if (string.Equals(device.CountryCode, "IT", StringComparison.Ordinal)
                && original.ZClosureNumber != await day.ZNumberAsync(device.Id, cancellationToken).ConfigureAwait(false))
            {
                throw FiscalRule.Broken("original_emission_id", "void_after_closure", "The fiscal day of the receipt is closed: issue a return instead.");
            }

            return;
        }

        var returned = reversals.Sum(r => r.TotalAmount);
        if (returned + draft.Lines.Sum(l => l.Gross()) > original.TotalAmount)
        {
            throw FiscalRule.Broken("lines", "return_exceeds_original", "The returned amount exceeds the receipt.", ("remaining", original.TotalAmount - returned));
        }
    }
}
