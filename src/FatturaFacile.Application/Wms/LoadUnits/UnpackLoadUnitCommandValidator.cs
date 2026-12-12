// <copyright file="UnpackLoadUnitCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Validates <see cref="UnpackLoadUnitCommand"/>.
/// </summary>
public sealed class UnpackLoadUnitCommandValidator : AbstractValidator<UnpackLoadUnitCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UnpackLoadUnitCommandValidator"/> class.
    /// </summary>
    /// <param name="lookups">The checks that need the database.</param>
    public UnpackLoadUnitCommandValidator(LoadUnitContentLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) => LoadUnitContentLookups.Check(failures, command.StockItemId, command.Quantity));
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckReferencesAsync(failures, command.StockItemId, command.LotId, cancellationToken));
    }
}
