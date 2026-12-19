// <copyright file="RejectRequestCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Validates <see cref="RejectRequestCommand"/>.</summary>
public sealed class RejectRequestCommandValidator : AbstractValidator<RejectRequestCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RejectRequestCommandValidator"/> class.</summary>
    public RejectRequestCommandValidator()
    {
        _ = RuleFor(c => c).Custom((c, context) => LmFieldRules.Text(context, "reason", c.Reason, 500, required: false));
    }
}
