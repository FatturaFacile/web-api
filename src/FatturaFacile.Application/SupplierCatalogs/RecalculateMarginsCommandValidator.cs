// <copyright file="RecalculateMarginsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SupplierCatalogs;
using FluentValidation;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Rules of <see cref="RecalculateMarginsCommand"/>.</summary>
public sealed class RecalculateMarginsCommandValidator : AbstractValidator<RecalculateMarginsCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RecalculateMarginsCommandValidator"/> class.
    /// </summary>
    public RecalculateMarginsCommandValidator()
    {
        _ = RuleFor(c => c.Input.Mode).Must(v => v is null || string.Equals(v, CatalogVocabulary.MarginModeMargin, StringComparison.Ordinal) || string.Equals(v, CatalogVocabulary.MarginModeAmount, StringComparison.Ordinal)).OverridePropertyName("mode");
        _ = RuleFor(c => c.Input.ItemIds).Must(v => v is null || v.Count <= 5000).OverridePropertyName("item_ids");

        // The lines of a quote cannot be repriced in place, so the option is refused rather than ignored.
        _ = RuleFor(c => c.Input.UpdateDraftQuotes).NotEqual(toCompare: true).OverridePropertyName("update_draft_quotes");
    }
}
