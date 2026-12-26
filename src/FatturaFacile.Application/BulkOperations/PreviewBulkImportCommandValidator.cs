// <copyright file="PreviewBulkImportCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Validates <see cref="PreviewBulkImportCommand"/>.</summary>
public sealed class PreviewBulkImportCommandValidator : AbstractValidator<PreviewBulkImportCommand>
{
    /// <summary>Initializes a new instance of the <see cref="PreviewBulkImportCommandValidator"/> class.</summary>
    public PreviewBulkImportCommandValidator()
    {
        _ = RuleFor(c => c.Input).SetValidator(new BulkImportInputValidator()).OverridePropertyName(string.Empty);
    }
}
