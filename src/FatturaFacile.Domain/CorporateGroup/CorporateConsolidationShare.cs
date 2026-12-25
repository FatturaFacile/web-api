// <copyright file="CorporateConsolidationShare.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CorporateGroup;

/// <summary>What one company contributes to an account of a consolidation.</summary>
/// <param name="CompanyId">The company.</param>
/// <param name="Debit">The debit in the group currency.</param>
/// <param name="Credit">The credit in the group currency.</param>
public sealed record CorporateConsolidationShare(Guid CompanyId, decimal Debit, decimal Credit);
