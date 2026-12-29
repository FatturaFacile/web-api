// <copyright file="ApplyNonProfitDefaultsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.NonProfit;

/// <summary>Creates the default categories, fee plans, family discount and fund templates.</summary>
/// <param name="Amounts">The annual fee by category code.</param>
/// <param name="FamilyDiscountPercentage">The discount from the second member of a household.</param>
/// <param name="FundTemplates">A value indicating whether to create the fund templates.</param>
public sealed record ApplyNonProfitDefaultsCommand(IReadOnlyDictionary<string, decimal>? Amounts, decimal? FamilyDiscountPercentage, bool FundTemplates)
    : IRequest<NonProfitDefaultsDto>;
