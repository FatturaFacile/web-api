// <copyright file="FxRevaluation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The revaluation of the open receivables or payables of one currency on one control account at a date (Laravel "FxRevaluation",
/// table "gl_fx_revaluations"): their book value at the historical rates against their value at the closing rate, and the entry of
/// the difference.
/// </summary>
/// <param name="revaluationDate">The date of the revaluation.</param>
/// <param name="side">The side (see <see cref="FxRevaluationSides"/>).</param>
/// <param name="currency">The foreign currency.</param>
/// <param name="accountId">The control account.</param>
/// <param name="closingRate">The closing rate, in foreign units per unit of the accounting currency.</param>
/// <param name="openAmount">The open amount in the foreign currency.</param>
/// <param name="bookValue">The book value in the accounting currency.</param>
/// <param name="revaluedValue">The value at the closing rate in the accounting currency.</param>
/// <param name="difference">The revalued value minus the book value.</param>
/// <param name="openItems">The number of open items.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The columns of a revaluation, bound by name by the persistence mapping.")]
public sealed class FxRevaluation(
    DateOnly revaluationDate,
    string side,
    string currency,
    Guid accountId,
    decimal closingRate,
    decimal openAmount,
    decimal bookValue,
    decimal revaluedValue,
    decimal difference,
    int openItems) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The number of decimals of the closing rate.
    /// </summary>
    public const int RateDecimals = 8;

    /// <summary>
    /// The number of decimals of the amounts.
    /// </summary>
    public const int AmountDecimals = 4;

    /// <summary>
    /// Gets the tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the date of the revaluation.
    /// </summary>
    public DateOnly RevaluationDate { get; } = revaluationDate;

    /// <summary>
    /// Gets the side: receivable or payable.
    /// </summary>
    public string Side { get; } = side;

    /// <summary>
    /// Gets the foreign currency.
    /// </summary>
    public string Currency { get; } = currency;

    /// <summary>
    /// Gets the control account.
    /// </summary>
    public Guid AccountId { get; } = accountId;

    /// <summary>
    /// Gets the closing rate.
    /// </summary>
    public decimal ClosingRate { get; } = closingRate;

    /// <summary>
    /// Gets the open amount in the foreign currency.
    /// </summary>
    public decimal OpenAmount { get; } = openAmount;

    /// <summary>
    /// Gets the book value in the accounting currency.
    /// </summary>
    public decimal BookValue { get; } = bookValue;

    /// <summary>
    /// Gets the value at the closing rate in the accounting currency.
    /// </summary>
    public decimal RevaluedValue { get; } = revaluedValue;

    /// <summary>
    /// Gets the difference between the revalued and the book value.
    /// </summary>
    public decimal Difference { get; } = difference;

    /// <summary>
    /// Gets the number of open items.
    /// </summary>
    public int OpenItems { get; } = openItems;

    /// <summary>
    /// Gets the entry of the difference, when one was posted.
    /// </summary>
    public Guid? JournalEntryId { get; private set; }

    /// <summary>
    /// Gets the date the entry is reversed on.
    /// </summary>
    public DateOnly? ReversalDate { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the unrealised gain is held back by the imparity principle.
    /// </summary>
    public bool ImparityDeferred { get; private set; }

    /// <summary>
    /// Gets the treatment applied to the difference (recognise, provision or suppress), when any.
    /// </summary>
    public string? TreatmentApplied { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Records the entry that posts the difference.
    /// </summary>
    /// <param name="journalEntryId">The entry.</param>
    /// <param name="reversalDate">The date the entry is reversed on.</param>
    /// <param name="imparityDeferred">Whether the gain is held back by the imparity principle.</param>
    /// <param name="treatment">The treatment applied.</param>
    public void Post(Guid journalEntryId, DateOnly reversalDate, bool imparityDeferred, string treatment)
    {
        JournalEntryId = journalEntryId;
        ReversalDate = reversalDate;
        ImparityDeferred = imparityDeferred;
        TreatmentApplied = treatment;
    }

    /// <summary>
    /// Records that the unrealised gain is not booked (suppressed by the imparity principle).
    /// </summary>
    /// <param name="treatment">The treatment applied.</param>
    public void Suppress(string treatment)
    {
        ImparityDeferred = true;
        TreatmentApplied = treatment;
    }
}
