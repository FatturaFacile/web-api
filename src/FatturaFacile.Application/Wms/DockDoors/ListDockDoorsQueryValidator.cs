// <copyright file="ListDockDoorsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation;

namespace FatturaFacile.Application.Wms.DockDoors;

/// <summary>
/// Validates <see cref="ListDockDoorsQuery"/> (the inline rules of the Laravel "DockDoorController::index").
/// </summary>
public sealed class ListDockDoorsQueryValidator : AbstractValidator<ListDockDoorsQuery>
{
    private const int SearchMaxLength = 100;

    /// <summary>
    /// Initializes a new instance of the <see cref="ListDockDoorsQueryValidator"/> class.
    /// </summary>
    public ListDockDoorsQueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (!string.IsNullOrEmpty(query.WarehouseId) && !Guid.TryParse(query.WarehouseId, out _))
            {
                ContractRules.Add(failures, "warehouse_id", "The warehouse id field must be a valid UUID.");
            }

            if (!string.IsNullOrEmpty(query.Direction) && !WmsDockDirections.All.Contains(query.Direction, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "direction", "The selected direction is invalid.");
            }

            WmsRules.BooleanFilter(failures, "is_active", query.IsActive);
            if (query.Search is { Length: > SearchMaxLength })
            {
                ContractRules.Add(failures, "search", "The search field must not be greater than 100 characters.");
            }
        });
    }
}
