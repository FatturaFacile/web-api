// <copyright file="QuoteDiscountListQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>Validates <see cref="QuoteDiscountListQuery"/>.</summary>
public sealed class QuoteDiscountListQueryValidator : AbstractValidator<QuoteDiscountListQuery>
{
    /// <summary>Initializes a new instance of the <see cref="QuoteDiscountListQueryValidator"/> class.</summary>
    /// <param name="banks">The bank accounts.</param>
    /// <param name="effects">The effects.</param>
    public QuoteDiscountListQueryValidator(IRepository<BankAccount> banks, IRepository<PortfolioEffect> effects)
    {
        this.Check((query, failures) => DiscountListRules.Check(failures, query.Body, withType: true));
        this.CheckLookups((query, failures, cancellationToken) =>
            DiscountListRules.CheckLookupsAsync(failures, query.Body, banks, effects, cancellationToken));
    }
}
