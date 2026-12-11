// <copyright file="ConfirmPickLineCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Picking;

/// <summary>
/// Validates <see cref="ConfirmPickLineCommand"/>.
/// </summary>
public sealed class ConfirmPickLineCommandValidator : AbstractValidator<ConfirmPickLineCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ConfirmPickLineCommandValidator"/> class.
    /// </summary>
    /// <param name="bins">The bins.</param>
    public ConfirmPickLineCommandValidator(IRepository<WarehouseBin> bins)
    {
        this.Required(c => c.Quantity.Value, "quantity");
        this.Between(c => c.Quantity.Value, "quantity", 0m, max: null);
        this.Exists(c => c.DestinationBinId.Value, "destination_bin_id", bins);
    }
}
