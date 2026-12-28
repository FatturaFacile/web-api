// <copyright file="ExecuteConsolidationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Validates <see cref="ExecuteConsolidationCommand"/>: its flags are booleans, read by the request binding.</summary>
public sealed class ExecuteConsolidationCommandValidator : AbstractValidator<ExecuteConsolidationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ExecuteConsolidationCommandValidator"/> class.</summary>
    public ExecuteConsolidationCommandValidator()
    {
        _ = RuleFor(c => c.PerimeterId).NotEmpty();
    }
}
