// <copyright file="ContractIndexationClause.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.RecurringContracts;

/// <summary>
/// The price indexation agreed in a recurring contract (table "contract_indexation_clauses").
/// </summary>
/// <param name="recurringContractId">The contract.</param>
/// <param name="indexType">The index followed, see <see cref="PriceIndexTypes"/>.</param>
/// <param name="baseIndexValue">The index value the contract started from.</param>
/// <param name="baseIndexPeriod">The month of the base value ("yyyy-MM").</param>
/// <param name="nextAdjustmentDate">The next day the prices may change.</param>
public sealed class ContractIndexationClause(Guid recurringContractId, string indexType, decimal baseIndexValue, string baseIndexPeriod, DateOnly nextAdjustmentDate)
    : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The months between two adjustments a new clause gets.</summary>
    public const int DefaultFrequencyMonths = 12;

    /// <summary>The share of the index change that is passed through by default.</summary>
    public const decimal DefaultPassThroughPercent = 100m;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the contract.</summary>
    public Guid RecurringContractId { get; } = recurringContractId;

    /// <summary>Gets the index followed.</summary>
    public string IndexType { get; private set; } = CatalogText.Required(indexType, 32, nameof(indexType));

    /// <summary>Gets the base index value.</summary>
    public decimal BaseIndexValue { get; private set; } = baseIndexValue;

    /// <summary>Gets the month of the base value.</summary>
    public string BaseIndexPeriod { get; private set; } = CatalogText.Required(baseIndexPeriod, 7, nameof(baseIndexPeriod));

    /// <summary>Gets the months between two adjustments.</summary>
    public int AdjustmentFrequencyMonths { get; private set; } = DefaultFrequencyMonths;

    /// <summary>Gets the share of the index change that is passed through, in percent.</summary>
    public decimal PassThroughPercent { get; private set; } = DefaultPassThroughPercent;

    /// <summary>Gets the lowest change applied, in percent.</summary>
    public decimal? FloorPercent { get; private set; }

    /// <summary>Gets the highest change applied, in percent.</summary>
    public decimal? CapPercent { get; private set; }

    /// <summary>Gets the next day the prices may change.</summary>
    public DateOnly NextAdjustmentDate { get; private set; } = nextAdjustmentDate;

    /// <summary>Gets when the prices were last adjusted.</summary>
    public DateTime? LastAdjustedAt { get; private set; }

    /// <summary>Gets a value indicating whether the clause is in force.</summary>
    public bool IsActive { get; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Replaces the index and the base of the clause.</summary>
    /// <param name="type">The index followed.</param>
    /// <param name="baseValue">The base index value.</param>
    /// <param name="basePeriod">The month of the base value.</param>
    /// <param name="nextAdjustment">The next adjustment day.</param>
    public void Revise(string type, decimal baseValue, string basePeriod, DateOnly nextAdjustment)
    {
        IndexType = CatalogText.Required(type, 32, nameof(type));
        BaseIndexValue = baseValue;
        BaseIndexPeriod = CatalogText.Required(basePeriod, 7, nameof(basePeriod));
        NextAdjustmentDate = nextAdjustment;
    }

    /// <summary>Moves the base of the clause to an index value that was applied to the prices.</summary>
    /// <param name="baseValue">The index value that is the new base.</param>
    /// <param name="basePeriod">The month of the new base.</param>
    /// <param name="nextAdjustment">The next adjustment day.</param>
    /// <param name="at">When the prices were adjusted.</param>
    public void RecordAdjustment(decimal baseValue, string basePeriod, DateOnly nextAdjustment, DateTime at)
    {
        Revise(IndexType, baseValue, basePeriod, nextAdjustment);
        LastAdjustedAt = at;
    }

    /// <summary>Replaces how often and by how much the prices follow the index.</summary>
    /// <param name="frequencyMonths">The months between two adjustments.</param>
    /// <param name="passThroughPercent">The share passed through, in percent.</param>
    /// <param name="floorPercent">The lowest change, or null.</param>
    /// <param name="capPercent">The highest change, or null.</param>
    public void SetAdjustment(int frequencyMonths, decimal passThroughPercent, decimal? floorPercent, decimal? capPercent)
    {
        AdjustmentFrequencyMonths = frequencyMonths;
        PassThroughPercent = passThroughPercent;
        FloorPercent = floorPercent;
        CapPercent = capPercent;
    }
}
