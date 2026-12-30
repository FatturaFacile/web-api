// <copyright file="GetMigrationTemplateFileQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DataMigration;

/// <summary>Validates <see cref="GetMigrationTemplateFileQuery"/>.</summary>
public sealed class GetMigrationTemplateFileQueryValidator : AbstractValidator<GetMigrationTemplateFileQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetMigrationTemplateFileQueryValidator"/> class.</summary>
    public GetMigrationTemplateFileQueryValidator()
    {
        _ = RuleFor(q => q.EntityType).Must(e => MigrationEntities.All.Contains(e, StringComparer.Ordinal)).WithMessage("The entity is not supported.").OverridePropertyName("entity_type");
        _ = RuleFor(q => q.Format).Must(f => f is null || string.Equals(f, "xlsx", StringComparison.Ordinal) || string.Equals(f, "csv", StringComparison.Ordinal)).WithMessage("The format is not supported.").OverridePropertyName("format");
        _ = RuleFor(q => q.Locale).MaximumLength(10).OverridePropertyName("locale");
    }
}
