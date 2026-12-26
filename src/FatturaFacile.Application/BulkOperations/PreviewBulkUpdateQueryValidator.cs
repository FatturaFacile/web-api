// <copyright file="PreviewBulkUpdateQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Validates <see cref="PreviewBulkUpdateQuery"/>.</summary>
public sealed class PreviewBulkUpdateQueryValidator : AbstractValidator<PreviewBulkUpdateQuery>
{
    /// <summary>Initializes a new instance of the <see cref="PreviewBulkUpdateQueryValidator"/> class.</summary>
    public PreviewBulkUpdateQueryValidator()
    {
        _ = RuleFor(q => q.Input).SetValidator(new BulkUpdateInputValidator()).OverridePropertyName(string.Empty);
    }
}
