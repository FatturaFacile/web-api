// <copyright file="BlockPayableItemCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Validates the hold of an item: the rules of the Laravel "PayablesBlockRequest".
/// </summary>
public sealed class BlockPayableItemCommandValidator : PayableReasonValidator<BlockPayableItemCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BlockPayableItemCommandValidator"/> class.
    /// </summary>
    public BlockPayableItemCommandValidator()
        : base(c => c.Reason.Value, required: true)
    {
        _ = RuleFor(c => c.Kind.Value)
            .NotEmpty()
            .WithMessage("The kind field is required.")
            .OverridePropertyName("kind");
        _ = RuleFor(c => c.Kind.Value)
            .Must(value => string.Equals(value, BlockPayableItemCommand.Dispute, StringComparison.Ordinal) || string.Equals(value, BlockPayableItemCommand.Block, StringComparison.Ordinal))
            .WithMessage("The selected kind is invalid.")
            .When(c => !string.IsNullOrEmpty(c.Kind.Value))
            .OverridePropertyName("kind");
    }
}
