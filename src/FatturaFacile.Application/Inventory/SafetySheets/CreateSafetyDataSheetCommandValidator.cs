// <copyright file="CreateSafetyDataSheetCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.SafetySheets;

/// <summary>
/// Validates <see cref="CreateSafetyDataSheetCommand"/> (the legacy inline rules of "SafetyDataSheetController::store").
/// </summary>
public sealed class CreateSafetyDataSheetCommandValidator : AbstractValidator<CreateSafetyDataSheetCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateSafetyDataSheetCommandValidator"/> class.
    /// </summary>
    /// <param name="products">The catalogue products.</param>
    /// <param name="sheets">The safety data sheets.</param>
    public CreateSafetyDataSheetCommandValidator(IRepository<CatalogProduct> products, IRepository<SafetyDataSheet> sheets)
    {
        this.Required(c => c.ProductId.Value, "product_id");
        this.Exists(c => c.ProductId.Value, "product_id", products);
        _ = RuleFor(c => c.Language.Value)
            .Must(v => !string.IsNullOrWhiteSpace(v))
            .WithMessage("The language field is required.")
            .OverridePropertyName("language");
        this.MaxLength(c => c.Language.Value, "language", SafetyDataSheet.LanguageMaxLength);
        _ = RuleFor(c => c.Language.Value)
            .MustAsync(async (command, language, ct) =>
            {
                var product = command.ProductId.Value;
                return string.IsNullOrWhiteSpace(language) || product is null || !await sheets.AnyAsync(s => s.ProductId == product && s.Language == language, ct).ConfigureAwait(false);
            })
            .WithMessage("The language has already been taken.")
            .OverridePropertyName("language");
        _ = RuleFor(c => c.Title.Value)
            .Must(v => !string.IsNullOrWhiteSpace(v))
            .WithMessage("The title field is required.")
            .OverridePropertyName("title");
        this.MaxLength(c => c.Title.Value, "title", SafetyDataSheet.TitleMaxLength);
    }
}
