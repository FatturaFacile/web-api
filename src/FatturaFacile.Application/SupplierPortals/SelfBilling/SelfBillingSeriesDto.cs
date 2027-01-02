// <copyright file="SelfBillingSeriesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>The numbering series.</summary>
/// <param name="Prefix">The prefix.</param>
/// <param name="NextNumber">The next number.</param>
/// <param name="Year">The year.</param>
/// <param name="YearlyReset">The yearly reset.</param>
/// <param name="Padding">The padding.</param>
public sealed record SelfBillingSeriesDto(string Prefix, int NextNumber, int? Year, bool YearlyReset, int Padding);
