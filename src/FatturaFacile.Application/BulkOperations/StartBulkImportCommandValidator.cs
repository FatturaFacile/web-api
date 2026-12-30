// <copyright file="StartBulkImportCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Validates <see cref="StartBulkImportCommand"/>.</summary>
public sealed class StartBulkImportCommandValidator : AbstractValidator<StartBulkImportCommand>
{
    /// <summary>Initializes a new instance of the <see cref="StartBulkImportCommandValidator"/> class.</summary>
    public StartBulkImportCommandValidator()
    {
        _ = RuleFor(c => c.Input).SetValidator(new BulkImportInputValidator()).OverridePropertyName(string.Empty);
    }
}
