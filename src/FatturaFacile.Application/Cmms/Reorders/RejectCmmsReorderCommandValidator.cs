// <copyright file="RejectCmmsReorderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Cmms.Reorders;

/// <summary>Validates <see cref="RejectCmmsReorderCommand"/>.</summary>
public sealed class RejectCmmsReorderCommandValidator : AbstractValidator<RejectCmmsReorderCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RejectCmmsReorderCommandValidator"/> class.</summary>
    public RejectCmmsReorderCommandValidator()
    {
        _ = RuleFor(x => x.Reason).MaximumLength(1000).WithMessage("The reason field must not be greater than 1000 characters.").OverridePropertyName("reason");
    }
}
