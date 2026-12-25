// <copyright file="FinalizePerimeterCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Validates <see cref="FinalizePerimeterCommand"/>: its flags are booleans, read by the request binding.</summary>
public sealed class FinalizePerimeterCommandValidator : AbstractValidator<FinalizePerimeterCommand>
{
    /// <summary>Initializes a new instance of the <see cref="FinalizePerimeterCommandValidator"/> class.</summary>
    public FinalizePerimeterCommandValidator()
    {
        _ = RuleFor(c => c.PerimeterId).NotEmpty();
    }
}
