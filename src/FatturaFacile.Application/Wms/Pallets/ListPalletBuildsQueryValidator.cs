// <copyright file="ListPalletBuildsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation;

namespace FatturaFacile.Application.Wms.Pallets;

/// <summary>
/// Validates the pallet filters.
/// </summary>
public sealed class ListPalletBuildsQueryValidator : AbstractValidator<ListPalletBuildsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListPalletBuildsQueryValidator"/> class.
    /// </summary>
    public ListPalletBuildsQueryValidator()
    {
            this.Check((query, failures) =>
            {
                WmsRules.UuidFilter(failures, "warehouse_id", query.WarehouseId);
                WmsRules.ChoiceFilter(failures, "status", query.Status, WmsPalletBuildStatuses.All);
                WmsRules.MaxLengthFilter(failures, "search", query.Search, 100);
            });
    }
}
