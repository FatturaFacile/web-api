// <copyright file="BulkApproveTransferSuggestionsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The bulk approve transfer suggestions command validator.</summary>
public sealed class BulkApproveTransferSuggestionsCommandValidator : AbstractValidator<BulkApproveTransferSuggestionsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="BulkApproveTransferSuggestionsCommandValidator"/> class.</summary>
    public BulkApproveTransferSuggestionsCommandValidator()
    {
        _ = RuleFor(c => c.Ids).NotEmpty().Must(ids => ids is null || (ids.Count <= 200 && new HashSet<Guid>(ids).Count == ids.Count))
            .WithMessage("Send up to 200 distinct ids.");
    }
}
