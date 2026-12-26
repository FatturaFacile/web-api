// <copyright file="AutoMapMigrationJobCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FluentValidation;

namespace FatturaFacile.Application.DataMigration;

/// <summary>Validates <see cref="AutoMapMigrationJobCommand"/>.</summary>
public sealed class AutoMapMigrationJobCommandValidator : AbstractValidator<AutoMapMigrationJobCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AutoMapMigrationJobCommandValidator"/> class.</summary>
    public AutoMapMigrationJobCommandValidator()
    {
        _ = RuleFor(c => c.MappingsByEntity)
            .Must(m => m?.All(e => MigrationSchema.Of(e.Key).Count > 0 && e.Value?.Count <= MigrationFileReader.MaxColumns) != false)
            .WithMessage("The mapping names an unknown entity or too many fields.")
            .OverridePropertyName("mappings_by_entity");
        _ = RuleFor(c => c.ValueTransformations)
            .Must(t => t?.Values.All(v => v.ValueKind != JsonValueKind.String || v.GetString()!.Length <= 20) != false)
            .WithMessage("A format is too long.")
            .OverridePropertyName("value_transformations");
    }
}
