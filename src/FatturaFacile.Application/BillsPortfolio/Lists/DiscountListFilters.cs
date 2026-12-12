// <copyright file="DiscountListFilters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>The filters of the lists.</summary>
/// <param name="ListType">The list type.</param>
/// <param name="Status">The status.</param>
/// <param name="BankAccountId">The bank account.</param>
public sealed record DiscountListFilters(string? ListType, string? Status, string? BankAccountId);
