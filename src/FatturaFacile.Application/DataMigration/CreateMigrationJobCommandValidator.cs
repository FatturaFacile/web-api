// <copyright file="CreateMigrationJobCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DataMigration;

/// <summary>Validates <see cref="CreateMigrationJobCommand"/>.</summary>
public sealed class CreateMigrationJobCommandValidator : AbstractValidator<CreateMigrationJobCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateMigrationJobCommandValidator"/> class.</summary>
    public CreateMigrationJobCommandValidator()
    {
        _ = RuleFor(c => c.SourceSystem).Must(s => MigrationSources.Find(s) is not null).WithMessage("The source system is not supported.").OverridePropertyName("source_system");
        _ = RuleFor(c => c.TargetEntities).NotEmpty().WithMessage("Select at least one entity.").OverridePropertyName("target_entities");
        _ = RuleForEach(c => c.TargetEntities).Must(e => MigrationEntities.All.Contains(e, StringComparer.Ordinal)).WithMessage("The entity is not supported.").OverridePropertyName("target_entities");
        _ = RuleFor(c => c.Content).NotNull().WithMessage("A file is required.").OverridePropertyName("file");
        _ = RuleFor(c => c.Content!.Value.Length).LessThanOrEqualTo(MigrationFileReader.MaxFileBytes).When(c => c.Content != null)
            .WithMessage("The file may not be larger than 10 MB.").OverridePropertyName("file");
        _ = RuleFor(c => c.FileName).NotEmpty().WithMessage("A file is required.").OverridePropertyName("file");
    }
}
