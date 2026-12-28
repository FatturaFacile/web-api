// <copyright file="OpenPosSessionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Validates <see cref="OpenPosSessionCommand"/>.</summary>
public sealed class OpenPosSessionCommandValidator : AbstractValidator<OpenPosSessionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="OpenPosSessionCommandValidator"/> class.</summary>
    public OpenPosSessionCommandValidator()
    {
        _ = RuleFor(c => c.PosTerminalId).NotEmpty().OverridePropertyName("pos_terminal_id");
        _ = RuleFor(c => c.OpeningCashFloat).NotNull().InclusiveBetween(0m, 9_999_999m).OverridePropertyName("opening_cash_float");
    }
}
