// <copyright file="ApproveCmmsReorderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Cmms.Reorders;

/// <summary>Validates <see cref="ApproveCmmsReorderCommand"/>.</summary>
public sealed class ApproveCmmsReorderCommandValidator : AbstractValidator<ApproveCmmsReorderCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ApproveCmmsReorderCommandValidator"/> class.</summary>
    public ApproveCmmsReorderCommandValidator()
    {
        _ = RuleFor(x => x.Id).NotEmpty();
    }
}
