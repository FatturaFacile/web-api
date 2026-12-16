// <copyright file="UpdateRollupVersionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ManufacturingCosting.Structure;
using FluentValidation;

namespace FatturaFacile.Application.ManufacturingCosting.Versions;

/// <summary>Validates <see cref="UpdateRollupVersionCommand"/>.</summary>
public sealed class UpdateRollupVersionCommandValidator : AbstractValidator<UpdateRollupVersionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateRollupVersionCommandValidator"/> class.</summary>
    /// <param name="source">The production structure.</param>
    public UpdateRollupVersionCommandValidator(IProductionStructureSource source)
    {
        this.Check((command, failures) => RollupVersionRules.Check(failures, command));
        this.CheckLookups((command, failures, cancellationToken) => RollupVersionRules.CheckItemsAsync(failures, command, source, cancellationToken));
    }
}
