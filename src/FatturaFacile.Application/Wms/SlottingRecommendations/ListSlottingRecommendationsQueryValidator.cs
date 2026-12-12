// <copyright file="ListSlottingRecommendationsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation;

namespace FatturaFacile.Application.Wms.SlottingRecommendations;

/// <summary>
/// Validates <see cref="ListSlottingRecommendationsQuery"/> (the inline rules of the Laravel "SlottingRecommendationController::index").
/// </summary>
public sealed class ListSlottingRecommendationsQueryValidator : AbstractValidator<ListSlottingRecommendationsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListSlottingRecommendationsQueryValidator"/> class.
    /// </summary>
    public ListSlottingRecommendationsQueryValidator()
    {
        this.Check((query, failures) =>
        {
            WmsRules.UuidFilter(failures, "warehouse_id", query.WarehouseId);
            WmsRules.ChoiceFilter(failures, "status", query.Status, WmsSlottingStatuses.All);
            WmsRules.ChoiceFilter(failures, "abc_class", query.AbcClass, WmsAbcClasses.All);
            WmsRules.UuidFilter(failures, "stock_item_id", query.StockItemId);
        });
    }
}
