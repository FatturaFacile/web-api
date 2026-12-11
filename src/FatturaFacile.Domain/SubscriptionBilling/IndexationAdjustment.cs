// <copyright file="IndexationAdjustment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SubscriptionBilling;

/// <summary>
/// The adjustment of the price of a subscription with an inflation index (table "sub_indexation_adjustments", Laravel
/// "IndexationAdjustment"): the indices compared, the percentage applied, the recurring amount before and after and the recalculation
/// sheet. There is one adjustment per subscription, effective day and index.
/// </summary>
public sealed class IndexationAdjustment : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="IndexationAdjustment"/> class.
    /// </summary>
    /// <param name="subscriptionId">The subscription.</param>
    /// <param name="indexType">The index, see <see cref="InflationIndexTypes"/>.</param>
    /// <param name="baseMonth">The month the variation is measured from.</param>
    /// <param name="referenceMonth">The month of the index applied.</param>
    /// <param name="effectiveDate">The day the adjustment takes effect.</param>
    /// <param name="calculationSheet">The recalculation sheet, as JSON.</param>
    public IndexationAdjustment(Guid subscriptionId, string indexType, DateOnly baseMonth, DateOnly referenceMonth, DateOnly effectiveDate, string calculationSheet)
    {
        SubscriptionId = subscriptionId;
        IndexType = indexType;
        BaseMonth = baseMonth;
        ReferenceMonth = referenceMonth;
        EffectiveDate = effectiveDate;
        CalculationSheet = calculationSheet;
    }

    /// <summary>Initializes a new instance of the <see cref="IndexationAdjustment"/> class for the persistence layer.</summary>
    private IndexationAdjustment()
    {
        IndexType = string.Empty;
        CalculationSheet = "{}";
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the subscription.</summary>
    public Guid SubscriptionId { get; }

    /// <summary>Gets the index.</summary>
    public string IndexType { get; }

    /// <summary>Gets the month the variation is measured from.</summary>
    public DateOnly BaseMonth { get; }

    /// <summary>Gets the month of the index applied.</summary>
    public DateOnly ReferenceMonth { get; }

    /// <summary>Gets the base index.</summary>
    public decimal BaseIndex { get; private set; }

    /// <summary>Gets the new index.</summary>
    public decimal NewIndex { get; private set; }

    /// <summary>Gets the variation of the index, in percent.</summary>
    public decimal VariationPercent { get; private set; }

    /// <summary>Gets the percentage applied to the price.</summary>
    public decimal AppliedPercent { get; private set; }

    /// <summary>Gets the recurring amount of one period before.</summary>
    public decimal OldRecurringAmount { get; private set; }

    /// <summary>Gets the recurring amount of one period after.</summary>
    public decimal NewRecurringAmount { get; private set; }

    /// <summary>Gets the monthly recurring revenue before.</summary>
    public decimal OldMrr { get; private set; }

    /// <summary>Gets the monthly recurring revenue after.</summary>
    public decimal NewMrr { get; private set; }

    /// <summary>Gets the day the adjustment takes effect.</summary>
    public DateOnly EffectiveDate { get; }

    /// <summary>Gets when the customer was told.</summary>
    public DateTime? NotifiedAt { get; }

    /// <summary>Gets the recalculation sheet, as JSON.</summary>
    public string CalculationSheet { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Records the figures of the adjustment.</summary>
    /// <param name="figures">The figures.</param>
    /// <param name="oldMrr">The monthly recurring revenue before.</param>
    /// <param name="newMrr">The monthly recurring revenue after.</param>
    public void Record(IndexationFigures figures, decimal oldMrr, decimal newMrr)
    {
        ArgumentNullException.ThrowIfNull(figures);
        BaseIndex = SubscriptionMoney.Round4(figures.BaseIndex);
        NewIndex = SubscriptionMoney.Round4(figures.NewIndex);
        VariationPercent = SubscriptionMoney.Round4(figures.VariationPercent);
        AppliedPercent = SubscriptionMoney.Round4(figures.AppliedPercent);
        OldRecurringAmount = SubscriptionMoney.Round2(figures.OldRecurringAmount);
        NewRecurringAmount = SubscriptionMoney.Round2(figures.NewRecurringAmount);
        OldMrr = SubscriptionMoney.Round2(oldMrr);
        NewMrr = SubscriptionMoney.Round2(newMrr);
    }
}
