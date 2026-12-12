// <copyright file="ListPickingCartsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation;

namespace FatturaFacile.Application.Wms.PickingCarts;

/// <summary>
/// Validates the filters of <see cref="ListPickingCartsQuery"/>.
/// </summary>
public sealed class ListPickingCartsQueryValidator : AbstractValidator<ListPickingCartsQuery>
{
    private const int SearchMaxLength = 100;

    /// <summary>
    /// Initializes a new instance of the <see cref="ListPickingCartsQueryValidator"/> class.
    /// </summary>
    public ListPickingCartsQueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (!string.IsNullOrEmpty(query.WarehouseId) && !Guid.TryParse(query.WarehouseId, out _))
            {
                ContractRules.Add(failures, "warehouse_id", "The warehouse id field must be a valid UUID.");
            }

            if (!string.IsNullOrEmpty(query.Status) && !WmsCartStatuses.All.Contains(query.Status, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "status", "The selected status is invalid.");
            }

            if (query.Search is { Length: > SearchMaxLength })
            {
                ContractRules.Add(failures, "search", "The search field must not be greater than 100 characters.");
            }
        });
    }
}
