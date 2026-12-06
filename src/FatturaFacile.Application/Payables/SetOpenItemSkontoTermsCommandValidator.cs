// <copyright file="SetOpenItemSkontoTermsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Validates the override of the cash discount terms: the rules of the Laravel "SkontoTermsOverrideRequest".
/// </summary>
public sealed class SetOpenItemSkontoTermsCommandValidator : OpenItemSkontoValidator<SetOpenItemSkontoTermsCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SetOpenItemSkontoTermsCommandValidator"/> class.
    /// </summary>
    public SetOpenItemSkontoTermsCommandValidator()
        : base(c => c.SkontoPercentage, c => c.SkontoDays, mustBePresent: true)
    {
    }
}
