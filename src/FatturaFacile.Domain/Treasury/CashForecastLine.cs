// <copyright file="CashForecastLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// An expected cash flow of a stored forecast, weighted by how sure it is, table "cash_forecast_lines" (Laravel "CashForecastLine").
/// </summary>
public sealed class CashForecastLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The source category of the expected collections of the customer invoices.</summary>
    public const string ReceivablesCategory = "ar_invoices";

    /// <summary>The source category of the expected payments of the supplier invoices.</summary>
    public const string PayablesCategory = "ap_procurement";

    /// <summary>The longest source category.</summary>
    public const int CategoryMaxLength = 40;

    /// <summary>The longest source reference.</summary>
    public const int ReferenceMaxLength = 100;

    /// <summary>
    /// Initializes a new instance of the <see cref="CashForecastLine"/> class.
    /// </summary>
    /// <param name="cashForecastId">The forecast the line belongs to.</param>
    /// <param name="projectedDate">The day the flow is expected on.</param>
    /// <param name="sourceCategory">The source category.</param>
    /// <param name="flowType">The direction, one of <see cref="ForecastFlowTypes"/>.</param>
    /// <param name="confidenceWeight">How sure the flow is, from 0 to 1.</param>
    /// <param name="expectedAmount">The expected amount.</param>
    /// <param name="currency">The ISO 4217 currency.</param>
    /// <param name="sourceReference">The reference of the source record, if any.</param>
    /// <param name="sourceEntityId">The source record, if any.</param>
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The columns of the record, as the Laravel table holds them.")]
    public CashForecastLine(Guid cashForecastId, DateOnly projectedDate, string sourceCategory, string flowType, decimal confidenceWeight, decimal expectedAmount, string currency, string? sourceReference, Guid? sourceEntityId)
    {
        CashForecastId = cashForecastId;
        ProjectedDate = projectedDate;
        SourceCategory = CatalogText.Required(sourceCategory, CategoryMaxLength, nameof(sourceCategory));
        FlowType = CatalogText.Required(flowType, 10, nameof(flowType));
        ConfidenceWeight = confidenceWeight;
        ExpectedAmount = expectedAmount;
        WeightedAmount = Math.Round(expectedAmount * confidenceWeight, 2, MidpointRounding.AwayFromZero);
        Currency = CatalogText.Required(currency, 3, nameof(currency)).ToUpperInvariant();
        SourceReference = CatalogText.Optional(sourceReference, ReferenceMaxLength, nameof(sourceReference));
        SourceEntityId = sourceEntityId;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="CashForecastLine"/> class for the persistence layer.
    /// </summary>
    private CashForecastLine()
    {
        SourceCategory = string.Empty;
        FlowType = string.Empty;
        Currency = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the forecast the line belongs to.
    /// </summary>
    public Guid CashForecastId { get; }

    /// <summary>
    /// Gets the day the flow is expected on.
    /// </summary>
    public DateOnly ProjectedDate { get; }

    /// <summary>
    /// Gets the source category.
    /// </summary>
    public string SourceCategory { get; }

    /// <summary>
    /// Gets the direction, one of <see cref="ForecastFlowTypes"/>.
    /// </summary>
    public string FlowType { get; }

    /// <summary>
    /// Gets how sure the flow is, from 0 to 1.
    /// </summary>
    public decimal ConfidenceWeight { get; }

    /// <summary>
    /// Gets the expected amount.
    /// </summary>
    public decimal ExpectedAmount { get; }

    /// <summary>
    /// Gets the expected amount weighted by the confidence.
    /// </summary>
    public decimal WeightedAmount { get; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public string Currency { get; }

    /// <summary>
    /// Gets the reference of the source record, if any.
    /// </summary>
    public string? SourceReference { get; }

    /// <summary>
    /// Gets the source record, if any.
    /// </summary>
    public Guid? SourceEntityId { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
