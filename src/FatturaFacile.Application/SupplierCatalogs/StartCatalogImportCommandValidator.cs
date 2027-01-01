// <copyright file="StartCatalogImportCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SupplierCatalogs;
using FluentValidation;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Rules of <see cref="StartCatalogImportCommand"/>.</summary>
public sealed class StartCatalogImportCommandValidator : AbstractValidator<StartCatalogImportCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="StartCatalogImportCommandValidator"/> class.
    /// </summary>
    public StartCatalogImportCommandValidator()
    {
        _ = RuleFor(c => c.Input.SupplierId).NotNull().OverridePropertyName("supplier_id");
        _ = RuleFor(c => c.Input.Content).Must(content => !content.IsEmpty).OverridePropertyName("file");
        _ = RuleFor(c => c.Input.Format).Must(v => v is null || CatalogVocabulary.ImportFormats.Contains(v, StringComparer.Ordinal)).OverridePropertyName("format");
        _ = RuleFor(c => c.Input.Currency).Length(3).When(c => c.Input.Currency is not null).OverridePropertyName("currency");
        _ = RuleFor(c => c.Input.DiffThreshold).InclusiveBetween(0m, 1000m).OverridePropertyName("diff_threshold");
    }
}
