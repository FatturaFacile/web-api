// <copyright file="RevaluePortfolioCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.FxHedging.Securities;

/// <summary>Validates <see cref="RevaluePortfolioCommand"/> (Laravel "RevaluePortfolioRequest").</summary>
public sealed class RevaluePortfolioCommandValidator : AbstractValidator<RevaluePortfolioCommand>
{
    private const int MaxPrices = 500;

    /// <summary>Initializes a new instance of the <see cref="RevaluePortfolioCommandValidator"/> class.</summary>
    public RevaluePortfolioCommandValidator()
    {
        this.Check((command, failures) =>
        {
            if (command.Prices.Value is not { } prices)
            {
                return;
            }

            if (prices.Count > MaxPrices)
            {
                ContractRules.Add(failures, "prices", "The prices field must not have more than 500 items.");
            }

            foreach (var (id, price) in prices.Where(p => p.Value < 0m))
            {
                ContractRules.Add(failures, "prices." + id, "The prices." + id + " field must be at least 0.");
            }
        });
    }
}
