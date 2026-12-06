// <copyright file="AccrueCommissionsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Sales.Commissions;

/// <summary>
/// Validates <see cref="AccrueCommissionsCommand"/> with the period rules of Laravel "CommissionPeriodRequest".
/// </summary>
public sealed class AccrueCommissionsCommandValidator : AbstractValidator<AccrueCommissionsCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AccrueCommissionsCommandValidator"/> class.
    /// </summary>
    public AccrueCommissionsCommandValidator()
    {
        _ = RuleFor(c => c.From.Value).RequiredFrom();
        _ = RuleFor(c => c.To.Value).RequiredTo(c => c.From.Value);
    }
}
