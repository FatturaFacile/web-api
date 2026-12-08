// <copyright file="ItalianVatAnnualPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger;
using FatturaFacile.Domain.ItalianVat;

namespace FatturaFacile.Application.ItalianVat.Annual;

/// <summary>
/// Turns a stored reconciliation into its response.
/// </summary>
public static class ItalianVatAnnualPresenter
{
    /// <summary>Presents a reconciliation.</summary>
    /// <param name="reconciliation">The reconciliation.</param>
    /// <returns>The response.</returns>
    public static ItalianVatAnnualDto Present(ItalianVatAnnualReconciliation reconciliation)
    {
        ArgumentNullException.ThrowIfNull(reconciliation);
        return new ItalianVatAnnualDto(
            reconciliation.Id,
            reconciliation.Year,
            reconciliation.Status,
            ItalianVatJson.Read<List<ItalianVatAnnualPeriod>>(reconciliation.PeriodsJson),
            ItalianVatMoney.Text(reconciliation.TotalOutputVat),
            ItalianVatMoney.Text(reconciliation.TotalInputVat),
            reconciliation.ProRataPercentage,
            ItalianVatMoney.Text(reconciliation.ProRataAdjustment),
            ItalianVatMoney.Text(reconciliation.PriorYearCredit),
            ItalianVatMoney.Text(reconciliation.InterestTotal),
            ItalianVatMoney.Text(reconciliation.PaidTotal),
            ItalianVatMoney.Text(reconciliation.AnnualDebit),
            ItalianVatMoney.Text(reconciliation.AnnualCredit),
            ItalianVatMoney.Text(reconciliation.LedgerBalance),
            ItalianVatMoney.Text(reconciliation.Difference),
            reconciliation.IsReconciled,
            ItalianVatJson.Read<List<ItalianVatAnnualDiagnostic>>(reconciliation.DiagnosticsJson),
            LedgerDateFormat.Instant(reconciliation.FinalizedAt));
    }
}
