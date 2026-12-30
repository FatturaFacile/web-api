// <copyright file="GetCustomsReconciliationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Customs.Dossiers;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>
/// Handles <see cref="GetCustomsReconciliationQuery"/>: each document counts once, at its latest version, and the ledger
/// side is read from the journal lines.
/// </summary>
/// <param name="gate">The finance gate.</param>
/// <param name="decisions">The decisions.</param>
/// <param name="settings">The customs settings.</param>
/// <param name="entries">The journal entries.</param>
/// <param name="lines">The journal lines.</param>
public sealed class GetCustomsReconciliationQueryHandler(
    CustomsFinanceGate gate,
    IRepository<CustomsAssessmentDecision> decisions,
    IRepository<CustomsSettings> settings,
    IRepository<JournalEntry> entries,
    IRepository<JournalLine> lines)
    : IRequestHandler<GetCustomsReconciliationQuery, CustomsReconciliationDto>
{
    /// <inheritdoc/>
    public Task<CustomsReconciliationDto> Handle(GetCustomsReconciliationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static decimal Assessed(CustomsAssessmentDecision decision)
    {
        if (decision.AmountNotCharged)
        {
            return 0m;
        }

        var amount = CustomsDossierCalculator.Round(CustomsAssessmentDocumentTypes.IsVat(decision.DocumentType) ? decision.VatAmount : decision.DutyAmount);
        return CustomsAssessmentDocumentTypes.IsRefund(decision.DocumentType) ? -amount : amount;
    }

    private async Task<CustomsReconciliationDto> HandleCoreAsync(GetCustomsReconciliationQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireAsync(cancellationToken).ConfigureAwait(false);
        var (from, to) = (request.DateFrom!.Value, request.DateTo!.Value);
        var found = await decisions
            .ListAsync(d => d.Direction == CustomsDeclarationTypes.Import && d.DocumentDate >= from && d.DocumentDate <= to, cancellationToken)
            .ConfigureAwait(false);
        var payable = (await settings.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).FirstOrDefault()?.CustomsPayableAccountId;

        var result = new List<CustomsReconciliationLineDto>();
        var groups = found
            .GroupBy(d => (d.Mrn, d.DocumentType))
            .OrderBy(g => g.Key.Mrn, StringComparer.Ordinal)
            .ThenBy(g => g.Key.DocumentType, StringComparer.Ordinal);
        foreach (var group in groups)
        {
            var latest = group.OrderBy(d => d.Version).Last();
            var assessed = Assessed(latest);
            var ledger = await LedgerAsync([.. group.Select(d => d.Id)], payable, cancellationToken).ConfigureAwait(false);
            result.Add(new CustomsReconciliationLineDto(latest.Mrn, latest.DocumentType, latest.Version, assessed, ledger, assessed - ledger, assessed == ledger));
        }

        var assessedTotal = result.Sum(l => l.Assessed);
        var ledgerTotal = result.Sum(l => l.Ledger);
        return new CustomsReconciliationDto(from, to, assessedTotal, ledgerTotal, assessedTotal - ledgerTotal, result);
    }

    private async Task<decimal> LedgerAsync(List<Guid> ids, Guid? payable, CancellationToken cancellationToken)
    {
        if (payable is not { } account)
        {
            return 0m;
        }

        var found = await entries
            .ListAsync(e => e.SourceDocumentType == CustomsLedgerPoster.Source && e.SourceDocumentId != null && ids.Contains(e.SourceDocumentId.Value), cancellationToken)
            .ConfigureAwait(false);
        var posted = found.Where(e => e.IsPosted).Select(e => e.Id).ToList();
        var booked = await lines.ListAsync(l => posted.Contains(l.JournalEntryId) && l.AccountId == account, cancellationToken).ConfigureAwait(false);
        return CustomsDossierCalculator.Round(booked.Sum(l => l.LedgerCredit() - l.LedgerDebit()));
    }
}
