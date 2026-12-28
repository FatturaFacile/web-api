// <copyright file="PatchMigrationStagingRowCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DataMigration;

/// <summary>Validates <see cref="PatchMigrationStagingRowCommand"/>.</summary>
public sealed class PatchMigrationStagingRowCommandValidator : AbstractValidator<PatchMigrationStagingRowCommand>
{
    /// <summary>Initializes a new instance of the <see cref="PatchMigrationStagingRowCommandValidator"/> class.</summary>
    public PatchMigrationStagingRowCommandValidator()
    {
        _ = RuleFor(c => c.Values).NotEmpty().WithMessage("Give at least one value.").OverridePropertyName("values");
        _ = RuleFor(c => c.Values)
            .Must(v => v is null || (v.Count <= MigrationFileReader.MaxColumns && v.Values.All(x => x is null || x.Length <= MigrationFileReader.MaxCellLength)))
            .WithMessage("The values are too large.")
            .OverridePropertyName("values");
    }
}
