// <copyright file="ListPickWavesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Inventory;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Waves;

/// <summary>
/// Validates <see cref="ListPickWavesQuery"/>.
/// </summary>
public sealed class ListPickWavesQueryValidator : AbstractValidator<ListPickWavesQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListPickWavesQueryValidator"/> class.
    /// </summary>
    public ListPickWavesQueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (!string.IsNullOrEmpty(query.WarehouseId) && !Guid.TryParse(query.WarehouseId, out _))
            {
                ContractRules.Add(failures, "warehouse_id", "The warehouse id field must be a valid UUID.");
            }

            if (!string.IsNullOrEmpty(query.Status) && !PickWave.Statuses.Contains(query.Status, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "status", "The selected status is invalid.");
            }
        });
    }
}
