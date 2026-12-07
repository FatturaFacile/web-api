// <copyright file="WithholdingSettlementCalculationService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Withholding;

/// <summary>
/// Calculates the withholding settlement of a month (Laravel "WithholdingSettlementService::calculate"). The tax is due when the
/// supplier is paid: each payment of the month on an invoice that carries withholdings withholds the part of the tax that matches
/// the part of the amount due that is paid. A settlement that is paid already is not calculated again; a calculated one is replaced.
/// The caller saves the changes.
/// </summary>
/// <param name="settlements">The settlement repository.</param>
/// <param name="lines">The settlement line repository.</param>
/// <param name="payments">The supplier payment repository.</param>
/// <param name="invoices">The supplier invoice repository.</param>
/// <param name="withholdings">The invoice withholding repository.</param>
/// <param name="currency">The accounting currency.</param>
/// <param name="actor">The acting user.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of the calculation: the settlements and lines it writes and the payments, invoices and withholdings it reads.")]
public sealed class WithholdingSettlementCalculationService(
    IRepository<WithholdingSettlement> settlements,
    IRepository<WithholdingSettlementLine> lines,
    IRepository<SupplierPayment> payments,
    IRepository<PassiveInvoice> invoices,
    IRepository<PassiveInvoiceWithholding> withholdings,
    AccountingCurrency currency,
    ClosingActor actor)
{
    private const int Decimals = 2;
    private const decimal Hundred = 100m;

    /// <summary>
    /// Calculates the settlement of a month and adds or updates it with its lines.
    /// </summary>
    /// <param name="year">The year.</param>
    /// <param name="month">The month (1 to 12).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settlement with its lines.</returns>
    /// <exception cref="FatturaFacile.Application.Exceptions.RequestValidationException">The settlement of the month is paid already.</exception>
    public Task<CalculatedWithholdingSettlement> CalculateAsync(int year, int month, CancellationToken cancellationToken) =>
        CalculateCoreAsync(year, month, cancellationToken);

    private static WithholdingLineAmounts Amounts(PassiveInvoiceWithholding withholding, decimal paid, decimal ratio)
    {
        var withheld = Math.Round(withholding.Amount * ratio, Decimals, MidpointRounding.AwayFromZero);
        return new WithholdingLineAmounts(
            withholding.Reason,
            WithholdingF24Codes.For(withholding.Type),
            paid + withheld,
            Taxable(withholding, withheld, paid + withheld, ratio),
            withholding.Rate,
            withheld,
            withholding.TaxableAmount is null);
    }

    private static decimal Taxable(PassiveInvoiceWithholding withholding, decimal withheld, decimal gross, decimal ratio)
    {
        var stated = withholding.TaxableAmount;
        var assumed = withholding.Rate > 0m ? withheld * Hundred / withholding.Rate : gross;
        return Math.Round(stated is null ? assumed : stated.Value * ratio, Decimals, MidpointRounding.AwayFromZero);
    }

    private async Task<CalculatedWithholdingSettlement> CalculateCoreAsync(int year, int month, CancellationToken cancellationToken)
    {
        var existing = (await settlements.ListAsync(s => s.Year == year && s.Month == month, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (existing is not null && !string.Equals(existing.Status, WithholdingSettlementStatuses.Calculated, StringComparison.Ordinal))
        {
            throw WithholdingSettlementErrors.Refuse(nameof(month), "The withholding settlement of this month is paid already.");
        }

        var settlement = existing ?? new WithholdingSettlement(year, month, await currency.CodeAsync(cancellationToken).ConfigureAwait(false));
        var built = await BuildLinesAsync(settlement, cancellationToken).ConfigureAwait(false);
        settlement.ApplyCalculation(built.Sum(l => l.WithheldAmount), built.Where(l => l.F24Code is not null).Sum(l => l.WithheldAmount), actor.Id);
        await StoreAsync(existing, settlement, built, cancellationToken).ConfigureAwait(false);
        return new CalculatedWithholdingSettlement(settlement, built);
    }

    private async Task StoreAsync(WithholdingSettlement? existing, WithholdingSettlement settlement, List<WithholdingSettlementLine> built, CancellationToken cancellationToken)
    {
        if (existing is null)
        {
            await settlements.AddAsync(settlement, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            settlements.Update(settlement);
            foreach (var old in await lines.ListAsync(l => l.WithholdingSettlementId == settlement.Id, cancellationToken).ConfigureAwait(false))
            {
                lines.Remove(old);
            }
        }

        foreach (var line in built)
        {
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task<List<WithholdingSettlementLine>> BuildLinesAsync(WithholdingSettlement settlement, CancellationToken cancellationToken)
    {
        var first = new DateOnly(settlement.Year, settlement.Month, 1);
        var last = first.AddMonths(1).AddDays(-1);
        var made = (await payments.ListAsync(p => p.Type == SupplierPayment.PaymentType && p.PaidAt >= first && p.PaidAt <= last, cancellationToken).ConfigureAwait(false))
            .OrderBy(p => p.PaidAt)
            .ThenBy(p => p.Id)
            .ToList();
        var invoiceIds = made.Select(p => p.PassiveInvoiceId).Distinct().ToList();
        var byInvoice = (await invoices.ListAsync(i => invoiceIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var taxes = (await withholdings.ListAsync(w => invoiceIds.Contains(w.PassiveInvoiceId), cancellationToken).ConfigureAwait(false))
            .ToLookup(w => w.PassiveInvoiceId);
        List<WithholdingSettlementLine> built = [];
        foreach (var payment in made)
        {
            if (!byInvoice.TryGetValue(payment.PassiveInvoiceId, out var invoice) || invoice.IsCreditNote || invoice.AmountDue <= 0m)
            {
                continue;
            }

            var ratio = Math.Min(1m, payment.Amount / invoice.AmountDue);
            foreach (var withholding in taxes[invoice.Id].OrderBy(w => w.Type, StringComparer.Ordinal).ThenBy(w => w.Id))
            {
                built.Add(new WithholdingSettlementLine(settlement.Id, invoice.Id, payment.Id, withholding.SupplierId, invoice.InvoiceNumber, payment.PaidAt, withholding.Type, Amounts(withholding, payment.Amount, ratio)));
            }
        }

        return built;
    }
}
