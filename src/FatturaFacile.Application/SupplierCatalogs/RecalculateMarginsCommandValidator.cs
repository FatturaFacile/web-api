// <copyright file="RecalculateMarginsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SupplierCatalogs;
using FluentValidation;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Rules of <see cref="RecalculateMarginsCommand"/>.</summary>
public sealed class RecalculateMarginsCommandValidator : AbstractValidator<RecalculateMarginsCommand>
{
    /// <summary>Creates the recalculate margins command validator.</summary>
    public RecalculateMarginsCommandValidator()
    {
        _ = RuleFor(c => c.Input.Mode).Must(v => v is null or CatalogVocabulary.MarginModeMargin or CatalogVocabulary.MarginModeAmount).OverridePropertyName("mode");
        _ = RuleFor(c => c.Input.ItemIds).Must(v => v is null || v.Count <= 5000).OverridePropertyName("item_ids");

        // The lines of a quote cannot be repriced in place, so the option is refused rather than ignored.
        _ = RuleFor(c => c.Input.UpdateDraftQuotes).NotEqual(true).OverridePropertyName("update_draft_quotes");
    }
}
