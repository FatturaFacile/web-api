// <copyright file="ConsolidationPosting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>A movement of a company, converted into the group currency and not yet scaled by the share of the group.</summary>
/// <param name="CompanyId">The company.</param>
/// <param name="Account">The account.</param>
/// <param name="Debit">The debit.</param>
/// <param name="Credit">The credit.</param>
public sealed record ConsolidationPosting(Guid CompanyId, ConsolidationAccount Account, decimal Debit, decimal Credit);
