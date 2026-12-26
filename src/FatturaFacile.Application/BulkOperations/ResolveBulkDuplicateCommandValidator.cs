// <copyright file="ResolveBulkDuplicateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Validates <see cref="ResolveBulkDuplicateCommand"/>.</summary>
public sealed class ResolveBulkDuplicateCommandValidator : AbstractValidator<ResolveBulkDuplicateCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ResolveBulkDuplicateCommandValidator"/> class.</summary>
    public ResolveBulkDuplicateCommandValidator()
    {
        _ = RuleFor(c => c.Action).Must(a => string.Equals(a, "merge", StringComparison.Ordinal) || string.Equals(a, "keep_both", StringComparison.Ordinal) || string.Equals(a, "dismiss", StringComparison.Ordinal))
            .WithMessage("The action must be merge, keep_both or dismiss.").OverridePropertyName("action");
    }
}
