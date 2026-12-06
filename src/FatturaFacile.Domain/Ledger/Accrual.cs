// <copyright file="Accrual.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// An accrual or deferral (rateo or risconto) at a cut-off date (Laravel "Accrual", table "gl_accruals"): the share of a cost or
/// revenue that belongs to the period before the cut-off (ratei) or after it (risconti), computed by days of coverage. It is posted
/// at the cut-off date and reversed automatically on the day after.
/// </summary>
/// <param name="accrualType">The type (see <see cref="AccrualTypes"/>).</param>
/// <param name="description">The description.</param>
/// <param name="totalAmount">The total amount of the cost or revenue.</param>
/// <param name="coverageStart">The first day of the coverage.</param>
/// <param name="coverageEnd">The last day of the coverage.</param>
/// <param name="cutoffDate">The cut-off date.</param>
/// <param name="coverageDays">The days of the coverage, both ends included.</param>
/// <param name="accruedDays">The days of the share that is accrued or deferred.</param>
/// <param name="amount">The amount of the share.</param>
/// <param name="incomeStatementAccountId">The income statement account.</param>
/// <param name="balanceSheetAccountId">The balance sheet account.</param>
/// <param name="reversalDate">The date the entry is reversed on.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The columns of an accrual, bound by name by the persistence mapping.")]
public sealed class Accrual(
    string accrualType,
    string description,
    decimal totalAmount,
    DateOnly coverageStart,
    DateOnly coverageEnd,
    DateOnly cutoffDate,
    int coverageDays,
    int accruedDays,
    decimal amount,
    Guid incomeStatementAccountId,
    Guid balanceSheetAccountId,
    DateOnly reversalDate) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the description.
    /// </summary>
    public const int DescriptionMaxLength = 255;

    /// <summary>
    /// The number of decimals of the amounts.
    /// </summary>
    public const int AmountDecimals = 4;

    /// <summary>
    /// Gets the tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the fiscal year of the cut-off, when known.
    /// </summary>
    public Guid? FiscalYearId { get; private set; }

    /// <summary>
    /// Gets the type.
    /// </summary>
    public string AccrualType { get; } = Require(accrualType);

    /// <summary>
    /// Gets where the accrual comes from (see <see cref="AccrualSourceTypes"/>).
    /// </summary>
    public string SourceType { get; private set; } = AccrualSourceTypes.Manual;

    /// <summary>
    /// Gets the type of the source document, when any.
    /// </summary>
    public string? SourceDocumentType { get; private set; }

    /// <summary>
    /// Gets the source document, when any.
    /// </summary>
    public Guid? SourceDocumentId { get; private set; }

    /// <summary>
    /// Gets the line of the source document the accrual is computed on, when any.
    /// </summary>
    public Guid? SourceLineId { get; private set; }

    /// <summary>
    /// Gets the number of the source document, when any.
    /// </summary>
    public string? SourceDocumentNumber { get; private set; }

    /// <summary>
    /// Gets the currency of the amounts.
    /// </summary>
    public string? Currency { get; private set; }

    /// <summary>
    /// Gets the description.
    /// </summary>
    public string Description { get; } = CatalogText.Required(description, DescriptionMaxLength, nameof(description));

    /// <summary>
    /// Gets the total amount of the cost or revenue.
    /// </summary>
    public decimal TotalAmount { get; } = totalAmount;

    /// <summary>
    /// Gets the first day of the coverage.
    /// </summary>
    public DateOnly CoverageStart { get; } = coverageStart;

    /// <summary>
    /// Gets the last day of the coverage.
    /// </summary>
    public DateOnly CoverageEnd { get; } = coverageEnd;

    /// <summary>
    /// Gets the cut-off date.
    /// </summary>
    public DateOnly CutoffDate { get; } = cutoffDate;

    /// <summary>
    /// Gets the days of the coverage.
    /// </summary>
    public int CoverageDays { get; } = coverageDays;

    /// <summary>
    /// Gets the days of the share that is accrued or deferred.
    /// </summary>
    public int AccruedDays { get; } = accruedDays;

    /// <summary>
    /// Gets the days of the coverage inside the fiscal year of the cut-off.
    /// </summary>
    public int? PeriodDays { get; private set; }

    /// <summary>
    /// Gets the amount recognised in the fiscal year of the cut-off.
    /// </summary>
    public decimal? RecognizedAmount { get; private set; }

    /// <summary>
    /// Gets the amount of the accrued or deferred share.
    /// </summary>
    public decimal Amount { get; } = amount;

    /// <summary>
    /// Gets the income statement account.
    /// </summary>
    public Guid IncomeStatementAccountId { get; } = incomeStatementAccountId;

    /// <summary>
    /// Gets the balance sheet account.
    /// </summary>
    public Guid BalanceSheetAccountId { get; } = balanceSheetAccountId;

    /// <summary>
    /// Gets the cost center, when any.
    /// </summary>
    public Guid? CostCenterId { get; private set; }

    /// <summary>
    /// Gets the entry of the accrual.
    /// </summary>
    public Guid? JournalEntryId { get; private set; }

    /// <summary>
    /// Gets the date the entry is reversed on.
    /// </summary>
    public DateOnly ReversalDate { get; } = reversalDate;

    /// <summary>
    /// Gets the reversal entry, once posted.
    /// </summary>
    public Guid? ReversalJournalEntryId { get; private set; }

    /// <summary>
    /// Gets the status: posted, or reversed once the reversal entry is posted.
    /// </summary>
    public string Status { get; private set; } = AccrualItemStatuses.Posted;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets where the accrual comes from.
    /// </summary>
    /// <param name="sourceType">The source type (see <see cref="AccrualSourceTypes"/>).</param>
    /// <param name="documentType">The type of the source document.</param>
    /// <param name="documentId">The source document.</param>
    /// <param name="lineId">The line of the source document.</param>
    /// <param name="documentNumber">The number of the source document.</param>
    /// <exception cref="ArgumentException">The source type is not valid.</exception>
    public void LinkSource(string sourceType, string? documentType, Guid? documentId, Guid? lineId, string? documentNumber)
    {
        if (!AccrualSourceTypes.IsValid(sourceType))
        {
            throw new ArgumentException("The accrual source type is not valid.", nameof(sourceType));
        }

        SourceType = sourceType;
        SourceDocumentType = CatalogText.Optional(documentType, JournalTypes.SourceTypeMaxLength, nameof(documentType));
        SourceDocumentId = documentId;
        SourceLineId = lineId;
        SourceDocumentNumber = CatalogText.Optional(documentNumber, DescriptionMaxLength, nameof(documentNumber));
    }

    /// <summary>
    /// Sets the fiscal year, the currency, the cost center and the competence figures of the accrual.
    /// </summary>
    /// <param name="fiscalYearId">The fiscal year, if known.</param>
    /// <param name="currency">The currency of the amounts.</param>
    /// <param name="costCenterId">The cost center, if any.</param>
    /// <param name="periodDays">The days of the coverage inside the fiscal year of the cut-off.</param>
    /// <param name="recognizedAmount">The amount recognised in that fiscal year.</param>
    public void Describe(Guid? fiscalYearId, string? currency, Guid? costCenterId, int? periodDays, decimal? recognizedAmount)
    {
        FiscalYearId = fiscalYearId;
        Currency = string.IsNullOrWhiteSpace(currency) ? null : currency.Trim().ToUpperInvariant();
        CostCenterId = costCenterId;
        PeriodDays = periodDays;
        RecognizedAmount = recognizedAmount;
    }

    /// <summary>
    /// Links the entry of the accrual.
    /// </summary>
    /// <param name="journalEntryId">The entry.</param>
    public void LinkJournal(Guid journalEntryId) => JournalEntryId = journalEntryId;

    /// <summary>
    /// Records the reversal entry; the accrual is then reversed.
    /// </summary>
    /// <param name="reversalJournalEntryId">The reversal entry.</param>
    public void MarkReversed(Guid reversalJournalEntryId)
    {
        ReversalJournalEntryId = reversalJournalEntryId;
        Status = AccrualItemStatuses.Reversed;
    }

    private static string Require(string value) =>
        AccrualTypes.IsValid(value) ? value : throw new ArgumentException("The accrual type is not valid.", nameof(value));
}
