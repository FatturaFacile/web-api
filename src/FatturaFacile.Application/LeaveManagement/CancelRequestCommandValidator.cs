// <copyright file="CancelRequestCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Validates <see cref="CancelRequestCommand"/>.</summary>
public sealed class CancelRequestCommandValidator : AbstractValidator<CancelRequestCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CancelRequestCommandValidator"/> class.</summary>
    public CancelRequestCommandValidator()
    {
        _ = RuleFor(c => c).Custom((c, context) => LmFieldRules.Text(context, "reason", c.Reason, 500, required: false));
    }
}
