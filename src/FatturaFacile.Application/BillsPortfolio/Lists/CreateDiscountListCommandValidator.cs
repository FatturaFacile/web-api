// <copyright file="CreateDiscountListCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>Validates <see cref="CreateDiscountListCommand"/>.</summary>
public sealed class CreateDiscountListCommandValidator : AbstractValidator<CreateDiscountListCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateDiscountListCommandValidator"/> class.</summary>
    /// <param name="banks">The bank accounts.</param>
    /// <param name="effects">The effects.</param>
    public CreateDiscountListCommandValidator(IRepository<BankAccount> banks, IRepository<PortfolioEffect> effects)
    {
        this.Check((command, failures) => DiscountListRules.Check(failures, command.Body, withType: true));
        this.CheckLookups((command, failures, cancellationToken) =>
            DiscountListRules.CheckLookupsAsync(failures, command.Body, banks, effects, cancellationToken));
    }
}
