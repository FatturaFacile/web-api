// <copyright file="ItalianVatAnnualReconciliation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ItalianVat;

/// <summary>
/// The annual VAT reconciliation of a year across its periodic settlements and the Erario c/IVA account.
/// </summary>
/// <param name="year">The tax year.</param>
public sealed class ItalianVatAnnualReconciliation(int year) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest status.</summary>
    public const int StatusMaxLength = 20;

    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the tax year.</summary>
    public int Year { get; } = year;

    /// <summary>Gets the status.</summary>
    public string Status { get; private set; } = ItalianVatAnnualStatuses.Draft;

    /// <summary>Gets the periodic settlements, as a JSON array.</summary>
    public string PeriodsJson { get; private set; } = "[]";

    /// <summary>Gets the VAT due of the year.</summary>
    public decimal TotalOutputVat { get; private set; }

    /// <summary>Gets the VAT deducted in the year.</summary>
    public decimal TotalInputVat { get; private set; }

    /// <summary>Gets the pro-rata percentage.</summary>
    public int ProRataPercentage { get; private set; } = 100;

    /// <summary>Gets the pro-rata adjustment.</summary>
    public decimal ProRataAdjustment { get; private set; }

    /// <summary>Gets the credit of the previous year.</summary>
    public decimal PriorYearCredit { get; private set; }

    /// <summary>Gets the quarterly interest of the year.</summary>
    public decimal InterestTotal { get; private set; }

    /// <summary>Gets the payments made, interest included.</summary>
    public decimal PaidTotal { get; private set; }

    /// <summary>Gets the VAT still due.</summary>
    public decimal AnnualDebit { get; private set; }

    /// <summary>Gets the VAT credit.</summary>
    public decimal AnnualCredit { get; private set; }

    /// <summary>Gets the balance of the Erario c/IVA account.</summary>
    public decimal LedgerBalance { get; private set; }

    /// <summary>Gets the difference between the settlements and the ledger.</summary>
    public decimal Difference { get; private set; }

    /// <summary>Gets a value indicating whether the year reconciles.</summary>
    public bool IsReconciled { get; private set; }

    /// <summary>Gets the diagnostics, as a JSON array.</summary>
    public string DiagnosticsJson { get; private set; } = "[]";

    /// <summary>Gets when the year was finalized (UTC).</summary>
    public DateTime? FinalizedAt { get; private set; }

    /// <summary>Gets who finalized the year.</summary>
    public Guid? FinalizedBy { get; private set; }

    /// <summary>Gets a value indicating whether the year is closed.</summary>
    public bool IsFinalized => string.Equals(Status, ItalianVatAnnualStatuses.Finalized, StringComparison.Ordinal);

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Stores a calculation.</summary>
    /// <param name="figures">The figures.</param>
    /// <exception cref="InvalidOperationException">The year is finalized.</exception>
    public void Apply(ItalianVatAnnualFigures figures)
    {
        ArgumentNullException.ThrowIfNull(figures);
        if (IsFinalized)
        {
            throw new InvalidOperationException("A finalized year is not recalculated.");
        }

        PeriodsJson = figures.PeriodsJson;
        TotalOutputVat = figures.TotalOutputVat;
        TotalInputVat = figures.TotalInputVat;
        ProRataPercentage = figures.ProRataPercentage;
        ProRataAdjustment = figures.ProRataAdjustment;
        PriorYearCredit = figures.PriorYearCredit;
        InterestTotal = figures.InterestTotal;
        PaidTotal = figures.PaidTotal;
        AnnualDebit = figures.AnnualDebit;
        AnnualCredit = figures.AnnualCredit;
        LedgerBalance = figures.LedgerBalance;
        Difference = figures.Difference;
        IsReconciled = figures.IsReconciled;
        DiagnosticsJson = figures.DiagnosticsJson;
    }

    /// <summary>Closes a reconciled year.</summary>
    /// <param name="at">The instant (UTC).</param>
    /// <param name="by">The user.</param>
    /// <exception cref="InvalidOperationException">The year does not reconcile.</exception>
    public void Close(DateTime at, Guid? by)
    {
        if (!IsReconciled)
        {
            throw new InvalidOperationException("Only a reconciled year is finalized.");
        }

        Status = ItalianVatAnnualStatuses.Finalized;
        FinalizedAt = at;
        FinalizedBy = by;
    }
}
