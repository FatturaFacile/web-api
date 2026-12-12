// <copyright file="UpdatePackingStationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.PackingStations;

/// <summary>
/// Validates <see cref="UpdatePackingStationCommand"/>.
/// </summary>
public sealed class UpdatePackingStationCommandValidator : AbstractValidator<UpdatePackingStationCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdatePackingStationCommandValidator"/> class.
    /// </summary>
    /// <param name="lookups">The database checks.</param>
    public UpdatePackingStationCommandValidator(PackingStationLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) => PackingStationRules.Check(failures, command, creating: false));
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckCodeAsync(failures, command.Code, command.PackingStationId, cancellationToken));
    }
}
