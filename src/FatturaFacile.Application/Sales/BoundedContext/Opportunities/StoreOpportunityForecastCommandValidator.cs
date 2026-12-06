// <copyright file="StoreOpportunityForecastCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales.BoundedContext;
using FluentValidation;

namespace FatturaFacile.Application.Sales.BoundedContext.Opportunities;

/// <summary>
/// Validates <see cref="StoreOpportunityForecastCommand"/> with the rules of the Laravel form request.
/// </summary>
public sealed class StoreOpportunityForecastCommandValidator : AbstractValidator<StoreOpportunityForecastCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="StoreOpportunityForecastCommandValidator"/> class.
    /// </summary>
    public StoreOpportunityForecastCommandValidator()
    {
        this.OptionalText(c => c.OpportunityCode.Value, "opportunity_code", 40);
        this.RequiredText(c => c.Title.Value, "title", 180);
        this.RequiredText(c => c.KanbanStage.Value, "kanban_stage", 40);
        this.OptionalNumber(c => c.WinProbabilityPct.Value, "win_probability_pct", min: 0m, max: 100m);
        this.RequiredNumber(c => c.GrossAmount.Value, "gross_amount", min: 0m, max: null);
        this.OptionalExactText(c => c.Currency.Value, "currency", 3);
        this.OptionalChoice(c => c.ForecastCategory.Value, "forecast_category", ForecastCategories.Values);
        this.OptionalNumber(c => c.SalesQuotaTarget.Value, "sales_quota_target", min: 0m, max: null);
        this.OptionalText(c => c.OwnerName.Value, "owner_name", 120);
    }
}
