// <copyright file="ChainReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DownPayments;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// Reads the full graph of a chain with its analytical matrix and ledger entries (Laravel "ChainReadService::detail").
/// </summary>
/// <param name="installments">The installments.</param>
/// <param name="links">The links.</param>
/// <param name="vatLines">The VAT lines of the links.</param>
/// <param name="deposits">The deposits.</param>
/// <param name="deductions">The deduction lines.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="ledger">The analytical ledger.</param>
public sealed class ChainReader(
    IRepository<DownPaymentInstallment> installments,
    IRepository<DownPaymentLink> links,
    IRepository<DownPaymentLinkVatLine> vatLines,
    IRepository<EarnestAndSecurityDeposit> deposits,
    IRepository<FinalSettlementDeductionLine> deductions,
    IRepository<Invoice> invoices,
    ChainLedger ledger)
{
    /// <summary>Reads a chain with everything that belongs to it. Whatever is waiting to be saved must be saved before.</summary>
    /// <param name="chain">The chain.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The full graph.</returns>
    public async Task<ChainDetailDto> DetailAsync(DownPaymentChain chain, CancellationToken cancellationToken)
    {
        await ledger.FlushAsync(cancellationToken).ConfigureAwait(false);
        var plan = await installments.ListAsync(i => i.ChainId == chain.Id, cancellationToken).ConfigureAwait(false);
        var chainLinks = await links.ListAsync(l => l.ChainId == chain.Id, cancellationToken).ConfigureAwait(false);
        var linkIds = chainLinks.Select(l => l.Id).ToList();
        var lines = linkIds.Count == 0 ? [] : await vatLines.ListAsync(v => linkIds.Contains(v.LinkId), cancellationToken).ConfigureAwait(false);
        var chainDeposits = await deposits.ListAsync(d => d.ChainId == chain.Id, cancellationToken).ConfigureAwait(false);
        var chainDeductions = await deductions.ListAsync(d => d.ChainId == chain.Id, cancellationToken).ConfigureAwait(false);
        var matrix = await ledger.MatrixAsync(chain, cancellationToken).ConfigureAwait(false);
        var orderedLinks = chainLinks.OrderBy(l => l.CreatedAt).ThenBy(l => l.Id).ToList();
        var orderedDeposits = chainDeposits.OrderBy(d => d.CreatedAt).ThenBy(d => d.Id).ToList();
        return new ChainDetailDto(ChainDto.From(chain))
        {
            Installments = [.. plan.OrderBy(i => i.Sequence).Select(InstallmentDto.From)],
            Links = [.. orderedLinks.Select(l => LinkDto.From(l, lines.Where(v => v.LinkId == l.Id)))],
            Deposits = [.. orderedDeposits.Select(DepositDto.From)],
            DeductionLines = [.. chainDeductions.OrderBy(d => d.CreatedAt).ThenBy(d => d.Id).Select(DeductionLineDto.From)],
            VatMatrix = matrix,
            JournalEntries = await JournalEntriesAsync(orderedLinks, orderedDeposits, cancellationToken).ConfigureAwait(false),
        };
    }

    private async Task<IReadOnlyList<JournalEntryRefDto>> JournalEntriesAsync(List<DownPaymentLink> chainLinks, List<EarnestAndSecurityDeposit> chainDeposits, CancellationToken cancellationToken)
    {
        var entries = new List<JournalEntryRefDto>();
        var documentIds = chainLinks.Where(l => l.DocumentId is not null).Select(l => l.DocumentId!.Value).Distinct().ToList();
        if (documentIds.Count > 0)
        {
            var found = await invoices.ListAsync(i => documentIds.Contains(i.Id) && i.JournalEntryId != null, cancellationToken).ConfigureAwait(false);
            entries.AddRange(found.Select(i => new JournalEntryRefDto("invoice", i.Id, i.InvoiceNumber, i.JournalEntryId!.Value)));
        }

        foreach (var deposit in chainDeposits)
        {
            if (deposit.JournalEntryId is { } receipt)
            {
                entries.Add(new JournalEntryRefDto("deposit_receipt", deposit.Id, deposit.ReceiptNumber, receipt));
            }

            if (deposit.ResolutionJournalEntryId is { } resolution)
            {
                entries.Add(new JournalEntryRefDto("deposit_resolution", deposit.Id, deposit.ReceiptNumber, resolution));
            }
        }

        return entries;
    }
}
