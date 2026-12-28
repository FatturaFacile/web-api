// <copyright file="StatutoryDossier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.StatutoryFinancials;

/// <summary>
/// The statutory financial statements of one fiscal year (table "sfs_dossiers", Mod 167). The generated statements and reports are
/// stored as JSON snapshots, so that later postings do not change a dossier that was not generated again.
/// </summary>
public sealed class StatutoryDossier : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the company of the fiscal year.</summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the fiscal year.</summary>
    public Guid FiscalYearId { get; set; }

    /// <summary>Gets or sets the comparative fiscal year.</summary>
    public Guid? ComparativePriorYearId { get; set; }

    /// <summary>Gets or sets the title.</summary>
    public string? Title { get; set; }

    /// <summary>Gets or sets the accounting standard.</summary>
    public string AccountingStandard { get; set; } = StatutoryVocabulary.ItOrdinary;

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = StatutoryVocabulary.Draft;

    /// <summary>Gets or sets the rounding mode.</summary>
    public string RoundingMode { get; set; } = StatutoryVocabulary.ExactCents;

    /// <summary>Gets or sets the income statement method.</summary>
    public string IncomeStatementMethod { get; set; } = StatutoryVocabulary.TotalCost;

    /// <summary>Gets or sets the cash flow method.</summary>
    public string CashFlowMethod { get; set; } = StatutoryVocabulary.Indirect;

    /// <summary>Gets or sets the language of the documents.</summary>
    public string Locale { get; set; } = "it";

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the share capital that replaces the ledger figure in the profit allocation.</summary>
    public decimal? ShareCapital { get; set; }

    /// <summary>Gets or sets the options (JSON).</summary>
    public string? OptionsJson { get; set; }

    /// <summary>Gets or sets the requested dividends, reserves and carried forward result (JSON).</summary>
    public string? AllocationInputsJson { get; set; }

    /// <summary>Gets or sets the computed profit allocation proposal (JSON).</summary>
    public string? ProfitAllocationJson { get; set; }

    /// <summary>Gets or sets the Swiss hidden reserves configuration (JSON).</summary>
    public string? HiddenReservesJson { get; set; }

    /// <summary>Gets or sets the evaluation of the hidden reserves (JSON).</summary>
    public string? HiddenReservesResultJson { get; set; }

    /// <summary>Gets or sets the balance sheet (JSON).</summary>
    public string? BalanceSheetJson { get; set; }

    /// <summary>Gets or sets the income statement (JSON).</summary>
    public string? IncomeStatementJson { get; set; }

    /// <summary>Gets or sets the cash flow statement (JSON).</summary>
    public string? CashFlowJson { get; set; }

    /// <summary>Gets or sets the rounding quadrature and the exact amounts (JSON).</summary>
    public string? QuadratureJson { get; set; }

    /// <summary>Gets or sets the reclassification report (JSON).</summary>
    public string? ReclassificationJson { get; set; }

    /// <summary>Gets or sets the dimensional threshold check (JSON).</summary>
    public string? EligibilityJson { get; set; }

    /// <summary>Gets or sets the net result of the income statement.</summary>
    public decimal? NetResult { get; set; }

    /// <summary>Gets or sets the outcome of the last package validation.</summary>
    public string ValidationStatus { get; set; } = StatutoryVocabulary.ValidationNotRun;

    /// <summary>Gets or sets the XBRL instance of the deposit package.</summary>
    public Guid? XbrlArtifactId { get; set; }

    /// <summary>Gets or sets when the statements were generated.</summary>
    public DateTime? GeneratedAt { get; set; }

    /// <summary>Gets or sets when the package was validated.</summary>
    public DateTime? ValidatedAt { get; set; }

    /// <summary>Gets or sets when the dossier was locked.</summary>
    public DateTime? LockedAt { get; set; }

    /// <summary>Gets or sets when the dossier was filed.</summary>
    public DateTime? FiledAt { get; set; }

    /// <summary>Gets or sets the reference of the filing.</summary>
    public string? FilingReference { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
