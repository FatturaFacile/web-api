// <copyright file="RejectTransferSuggestionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The reject transfer suggestion command validator.</summary>
public sealed class RejectTransferSuggestionCommandValidator : AbstractValidator<RejectTransferSuggestionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RejectTransferSuggestionCommandValidator"/> class.</summary>
    public RejectTransferSuggestionCommandValidator()
    {
        _ = RuleFor(c => c.Reason).MaximumLength(500);
    }
}
