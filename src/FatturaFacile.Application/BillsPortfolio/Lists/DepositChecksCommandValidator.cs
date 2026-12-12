// <copyright file="DepositChecksCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>Validates <see cref="DepositChecksCommand"/>.</summary>
public sealed class DepositChecksCommandValidator : AbstractValidator<DepositChecksCommand>
{
    /// <summary>Initializes a new instance of the <see cref="DepositChecksCommandValidator"/> class.</summary>
    /// <param name="banks">The bank accounts.</param>
    /// <param name="effects">The effects.</param>
    public DepositChecksCommandValidator(IRepository<BankAccount> banks, IRepository<PortfolioEffect> effects)
    {
        this.Check((command, failures) => DiscountListRules.Check(failures, command.Body, withType: false));
        this.CheckLookups((command, failures, cancellationToken) =>
            DiscountListRules.CheckLookupsAsync(failures, command.Body, banks, effects, cancellationToken));
    }
}
