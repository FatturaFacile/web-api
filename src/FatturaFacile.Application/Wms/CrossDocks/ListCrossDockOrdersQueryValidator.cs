// <copyright file="ListCrossDockOrdersQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation;

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// Validates <see cref="ListCrossDockOrdersQuery"/>.
/// </summary>
public sealed class ListCrossDockOrdersQueryValidator : AbstractValidator<ListCrossDockOrdersQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListCrossDockOrdersQueryValidator"/> class.
    /// </summary>
    public ListCrossDockOrdersQueryValidator()
    {
        this.Check((query, failures) =>
        {
            WmsRules.UuidFilter(failures, "warehouse_id", query.WarehouseId);
            WmsRules.ChoiceFilter(failures, "status", query.Status, WmsCrossDockStatuses.All);
            WmsRules.MaxLengthFilter(failures, "search", query.Search, CrossDockOrder.ReferenceMaxLength);
        });
    }
}
