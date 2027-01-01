// <copyright file="BulkApproveTransferSuggestionsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The bulk approve transfer suggestions command validator.</summary>
public sealed class BulkApproveTransferSuggestionsCommandValidator : AbstractValidator<BulkApproveTransferSuggestionsCommand>
{
    /// <summary>Initializes a new instance.</summary>
    public BulkApproveTransferSuggestionsCommandValidator()
    {
        _ = RuleFor(c => c.Ids).NotEmpty().Must(ids => ids is null || (ids.Count <= 200 && ids.Distinct().Count() == ids.Count))
            .WithMessage("Send up to 200 distinct ids.");
    }
}
