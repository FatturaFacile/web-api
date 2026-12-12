// <copyright file="CheckIbanQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.Iban;

/// <summary>
/// Validates <see cref="CheckIbanQuery"/>, worded like the Laravel "CheckIbanRequest".
/// </summary>
public sealed class CheckIbanQueryValidator : AbstractValidator<CheckIbanQuery>
{
    private const int IbanInputMaxLength = 64;

    /// <summary>
    /// Initializes a new instance of the <see cref="CheckIbanQueryValidator"/> class.
    /// </summary>
    public CheckIbanQueryValidator()
    {
        this.Check((query, failures) => ContractRules.Text(failures, "iban", query.Iban, Presence.Required, IbanInputMaxLength));
    }
}
