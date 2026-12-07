// <copyright file="EnasarcoCommissionReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Enasarco;

/// <summary>
/// Reads the commissions of the agents from the supplier invoices: an agent is a supplier whose invoice carries an ENASARCO
/// withholding (type "RT04"); the commissions are the net amount of those invoices dated in the period, less the credit notes.
/// </summary>
/// <param name="withholdings">The invoice withholding repository.</param>
/// <param name="invoices">The supplier invoice repository.</param>
public sealed class EnasarcoCommissionReader(IRepository<PassiveInvoiceWithholding> withholdings, IRepository<PassiveInvoice> invoices)
{
    /// <summary>
    /// The withholding type of the ENASARCO contribution in the e-invoice.
    /// </summary>
    public const string WithholdingType = "RT04";

    /// <summary>
    /// Reads the commissions of the agents in a period.
    /// </summary>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The commissions by agent, sorted by agent.</returns>
    public Task<IReadOnlyList<EnasarcoAgentCommission>> ReadAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken) =>
        ReadCoreAsync(from, to, cancellationToken);

    private async Task<IReadOnlyList<EnasarcoAgentCommission>> ReadCoreAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var tagged = (await withholdings.ListAsync(w => w.Type == WithholdingType, cancellationToken).ConfigureAwait(false))
            .Select(w => w.PassiveInvoiceId)
            .Distinct()
            .ToList();
        var inPeriod = await invoices.ListAsync(i => tagged.Contains(i.Id) && i.Date >= from && i.Date <= to, cancellationToken).ConfigureAwait(false);
        return
        [
            .. inPeriod
                .GroupBy(i => i.SupplierId)
                .OrderBy(g => g.Key)
                .Select(g => new EnasarcoAgentCommission(g.Key, g.Count(), g.Sum(i => i.IsCreditNote ? -i.TotalNet : i.TotalNet))),
        ];
    }
}
