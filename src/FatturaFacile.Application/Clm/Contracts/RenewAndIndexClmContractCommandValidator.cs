// <copyright file="RenewAndIndexClmContractCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Clm.Contracts;

/// <summary>
/// Validates <see cref="RenewAndIndexClmContractCommand"/> (Laravel "RenewAndIndexClmContractRequest").
/// </summary>
public sealed class RenewAndIndexClmContractCommandValidator : AbstractValidator<RenewAndIndexClmContractCommand>
{
    private const decimal MaxPercentage = 100m;

    /// <summary>
    /// Initializes a new instance of the <see cref="RenewAndIndexClmContractCommandValidator"/> class.
    /// </summary>
    public RenewAndIndexClmContractCommandValidator()
    {
        _ = RuleFor(c => c.IndexationPercentage).InclusiveBetween(-MaxPercentage, MaxPercentage);
    }
}
