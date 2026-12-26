// <copyright file="SaveMigrationTemplateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DataMigration;

/// <summary>Validates <see cref="SaveMigrationTemplateCommand"/>.</summary>
public sealed class SaveMigrationTemplateCommandValidator : AbstractValidator<SaveMigrationTemplateCommand>
{
    private const int MaxJsonLength = 20_000;

    /// <summary>Initializes a new instance of the <see cref="SaveMigrationTemplateCommandValidator"/> class.</summary>
    public SaveMigrationTemplateCommandValidator()
    {
        _ = RuleFor(c => c.Name).NotEmpty().MaximumLength(160).OverridePropertyName("name");
        _ = RuleFor(c => c.SourceSystem).Must(s => MigrationSources.Find(s) is not null).WithMessage("The source system is not supported.").OverridePropertyName("source_system");
        _ = RuleFor(c => c.EntityType).Must(e => MigrationEntities.All.Contains(e, StringComparer.Ordinal)).WithMessage("The entity is not supported.").OverridePropertyName("entity_type");
        _ = RuleFor(c => c.ColumnMappings).NotEmpty().OverridePropertyName("column_mappings");
        _ = RuleFor(c => c.ColumnMappings).Must(m => m is null || MigrationJson.Serialize(m).Length <= MaxJsonLength).WithMessage("The mapping is too large.").OverridePropertyName("column_mappings");
        _ = RuleFor(c => c.ValueTransformations).Must(m => m is null || MigrationJson.Serialize(m).Length <= MaxJsonLength).WithMessage("The formats are too large.").OverridePropertyName("value_transformations");
    }
}
