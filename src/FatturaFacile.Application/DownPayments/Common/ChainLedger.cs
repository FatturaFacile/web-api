// <copyright file="ChainLedger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.DownPayments;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// The analytical ledger of a chain per VAT rate (Laravel "ChainLedger"): what the source holds, what the advance invoices and pro-forma
/// requests took of it, what credit notes gave back, what the final invoice deducted and what is still open. Also keeps the totals and
/// the status of the chain in line with its links.
/// </summary>
/// <param name="links">The links.</param>
/// <param name="vatLines">The VAT lines of the links.</param>
/// <param name="deposits">The deposits.</param>
/// <param name="installments">The installments.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ChainLedger(
    IRepository<DownPaymentLink> links,
    IRepository<DownPaymentLinkVatLine> vatLines,
    IRepository<EarnestAndSecurityDeposit> deposits,
    IRepository<DownPaymentInstallment> installments,
    IUnitOfWork unitOfWork)
{
    private const decimal Hundred = 100m;

    /// <summary>
    /// Gets the residual of the order per VAT rate: the net the source holds less what advances and open requests still take of it
    /// (credit notes give theirs back).
    /// </summary>
    /// <param name="chain">The chain.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The net still open per rate.</returns>
    public async Task<IReadOnlyList<VatBase>> ResidualBasesAsync(DownPaymentChain chain, CancellationToken cancellationToken)
    {
        var matrix = await MatrixAsync(chain, cancellationToken).ConfigureAwait(false);
        return [.. matrix.Select(row => new VatBase(row.VatRate, row.ResidualNet))];
    }

    /// <summary>Saves whatever is waiting to be saved, so the reads that follow see it.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when everything is saved.</returns>
    public async Task FlushAsync(CancellationToken cancellationToken) => _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

    /// <summary>Builds the analytical matrix of a chain.</summary>
    /// <param name="chain">The chain.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>One row per VAT rate, by rate.</returns>
    public async Task<IReadOnlyList<VatMatrixRowDto>> MatrixAsync(DownPaymentChain chain, CancellationToken cancellationToken)
    {
        var rows = new SortedDictionary<decimal, RateTotals>();
        foreach (var vatBase in DownPaymentJson.ReadBases(chain))
        {
            rows[Round(vatBase.Rate)] = new RateTotals { ContractNet = Round(vatBase.Net) };
        }

        var all = await links.ListAsync(l => l.ChainId == chain.Id, cancellationToken).ConfigureAwait(false);
        var counted = all
            .Where(l => !string.Equals(l.Status, LinkStatuses.Cancelled, StringComparison.Ordinal) && !string.Equals(l.Status, LinkStatuses.Converted, StringComparison.Ordinal) && (string.Equals(l.LinkType, LinkTypes.AdvanceInvoiceTd02, StringComparison.Ordinal) || string.Equals(l.LinkType, LinkTypes.ProformaAdvanceRequest, StringComparison.Ordinal)))
            .ToDictionary(l => l.Id);
        var ids = counted.Keys.ToList();
        IReadOnlyList<DownPaymentLinkVatLine> lines = [];
        if (ids.Count > 0)
        {
            lines = await vatLines.ListAsync(v => ids.Contains(v.LinkId), cancellationToken).ConfigureAwait(false);
        }

        foreach (var line in lines)
        {
            var rate = Round(line.VatPercentage);
            if (!rows.TryGetValue(rate, out var totals))
            {
                totals = new RateTotals();
                rows[rate] = totals;
            }

            if (string.Equals(counted[line.LinkId].LinkType, LinkTypes.ProformaAdvanceRequest, StringComparison.Ordinal))
            {
                totals.RequestedNet += line.NetAmount;
                totals.RequestedVat += line.VatAmount;
                totals.RequestedGross += line.GrossAmount;
                continue;
            }

            totals.Add(line);
        }

        return [.. rows.Select(pair => pair.Value.ToRow(pair.Key))];
    }

    /// <summary>
    /// Re-derives the totals and the status of a chain from its links and deposits. Whatever is waiting to be saved is saved first, so the
    /// derivation sees it.
    /// </summary>
    /// <param name="chain">The chain.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The chain, tracked for update.</returns>
    public async Task<DownPaymentChain> RefreshAsync(DownPaymentChain chain, CancellationToken cancellationToken)
    {
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var net = 0m;
        var vat = 0m;
        foreach (var vatBase in DownPaymentJson.ReadBases(chain))
        {
            net += vatBase.Net;
            vat += Round(vatBase.Net * vatBase.Rate / Hundred);
        }

        var matrix = await MatrixAsync(chain, cancellationToken).ConfigureAwait(false);
        var chainDeposits = await deposits.ListAsync(d => d.ChainId == chain.Id, cancellationToken).ConfigureAwait(false);
        var held = chainDeposits.Where(d => string.Equals(d.Status, DepositStatuses.HeldActive, StringComparison.Ordinal)).ToList();
        var totals = new ChainTotals(
            Round(net),
            Round(vat),
            Round(matrix.Sum(r => r.InvoicedNet)),
            Round(matrix.Sum(r => r.InvoicedVat)),
            Round(matrix.Sum(r => r.CreditedGross)),
            Round(held.Where(d => string.Equals(d.DepositType, DepositTypes.EarnestMoney, StringComparison.Ordinal)).Sum(d => d.Amount)),
            Round(held.Where(d => string.Equals(d.DepositType, DepositTypes.SecurityDeposit, StringComparison.Ordinal)).Sum(d => d.Amount)),
            Round(matrix.Sum(r => r.ResidualGross)));
        chain.ApplyLedger(totals, await StatusOfAsync(chain, chainDeposits, cancellationToken).ConfigureAwait(false));
        return chain;
    }

    private static decimal Round(decimal amount) => DocumentTotalsCalculator.Round(amount);

    private async Task<string> StatusOfAsync(DownPaymentChain chain, IReadOnlyList<EarnestAndSecurityDeposit> chainDeposits, CancellationToken cancellationToken)
    {
        if (string.Equals(chain.Status, ChainStatuses.Cancelled, StringComparison.Ordinal))
        {
            return ChainStatuses.Cancelled;
        }

        if (chain.FinalInvoiceId is not null)
        {
            return ChainStatuses.Settled;
        }

        var chainLinks = await links.ListAsync(l => l.ChainId == chain.Id, cancellationToken).ConfigureAwait(false);
        if (chainDeposits.Any(d => string.Equals(d.Status, DepositStatuses.ForfeitedOnBreach, StringComparison.Ordinal)))
        {
            return ChainStatuses.Forfeited;
        }

        if (chainLinks.Any(l => string.Equals(l.Status, LinkStatuses.Settled, StringComparison.Ordinal)))
        {
            return ChainStatuses.PartiallySettled;
        }

        var any = chainLinks.Count > 0 || chainDeposits.Count > 0 || await installments.AnyAsync(i => i.ChainId == chain.Id, cancellationToken).ConfigureAwait(false);
        return any ? ChainStatuses.Active : ChainStatuses.Draft;
    }

    private sealed class RateTotals
    {
        public decimal ContractNet { get; set; }

        public decimal RequestedNet { get; set; }

        public decimal RequestedVat { get; set; }

        public decimal RequestedGross { get; set; }

        public decimal InvoicedNet { get; private set; }

        public decimal InvoicedVat { get; private set; }

        public decimal InvoicedGross { get; private set; }

        public decimal CreditedNet { get; private set; }

        public decimal CreditedVat { get; private set; }

        public decimal CreditedGross { get; private set; }

        public decimal SettledNet { get; private set; }

        public decimal SettledVat { get; private set; }

        public decimal SettledGross { get; private set; }

        public decimal DeductibleNet { get; private set; }

        public decimal DeductibleVat { get; private set; }

        public decimal DeductibleGross { get; private set; }

        public void Add(DownPaymentLinkVatLine line)
        {
            InvoicedNet += line.NetAmount;
            InvoicedVat += line.VatAmount;
            InvoicedGross += line.GrossAmount;
            CreditedNet += line.CreditedNetAmount;
            CreditedVat += line.CreditedVatAmount;
            CreditedGross += line.CreditedGrossAmount;
            SettledNet += line.SettledNetAmount;
            SettledVat += line.SettledVatAmount;
            SettledGross += line.SettledGrossAmount;
            DeductibleNet += line.ResidualNetAmount;
            DeductibleVat += line.ResidualVatAmount;
            DeductibleGross += line.ResidualGrossAmount;
        }

        public VatMatrixRowDto ToRow(decimal rate)
        {
            var contractVat = Round(ContractNet * rate / Hundred);
            var residualNet = Math.Max(0m, Round(ContractNet - (InvoicedNet - CreditedNet + RequestedNet)));
            var residualVat = Round(residualNet * rate / Hundred);
            return new VatMatrixRowDto(
                rate,
                ContractNet,
                contractVat,
                Round(ContractNet + contractVat),
                Round(RequestedNet),
                Round(RequestedVat),
                Round(RequestedGross),
                Round(InvoicedNet),
                Round(InvoicedVat),
                Round(InvoicedGross),
                Round(CreditedNet),
                Round(CreditedVat),
                Round(CreditedGross),
                Round(SettledNet),
                Round(SettledVat),
                Round(SettledGross),
                Round(DeductibleNet),
                Round(DeductibleVat),
                Round(DeductibleGross),
                residualNet,
                residualVat,
                Round(residualNet + residualVat));
        }
    }
}
