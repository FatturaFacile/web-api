// <copyright file="ExecuteBulkUpdateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Validates <see cref="ExecuteBulkUpdateCommand"/>.</summary>
public sealed class ExecuteBulkUpdateCommandValidator : AbstractValidator<ExecuteBulkUpdateCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ExecuteBulkUpdateCommandValidator"/> class.</summary>
    public ExecuteBulkUpdateCommandValidator()
    {
        _ = RuleFor(c => c.Input).SetValidator(new BulkUpdateInputValidator()).OverridePropertyName(string.Empty);
    }
}
