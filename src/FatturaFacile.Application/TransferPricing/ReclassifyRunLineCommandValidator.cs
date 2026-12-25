// <copyright file="ReclassifyRunLineCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Validates a reclassification.</summary>
public sealed class ReclassifyRunLineCommandValidator : AbstractValidator<ReclassifyRunLineCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ReclassifyRunLineCommandValidator"/> class.</summary>
    public ReclassifyRunLineCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) => RunInputChecks.Override(context, string.Empty, command.Change));
    }
}
