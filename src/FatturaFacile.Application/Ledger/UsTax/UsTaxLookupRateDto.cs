// <copyright file="UsTaxLookupRateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// A jurisdiction and the rate that applies to a place on a day, as the lookup returns it.
/// </summary>
/// <param name="JurisdictionId">The jurisdiction.</param>
/// <param name="Code">The code of the jurisdiction.</param>
/// <param name="Name">The name of the jurisdiction.</param>
/// <param name="Level">The level of the jurisdiction.</param>
/// <param name="RatePercent">The rate in percent, with four decimals.</param>
/// <param name="AppliesToShipping">Whether the rate applies to the shipping charge.</param>
public sealed record UsTaxLookupRateDto(Guid JurisdictionId, string Code, string Name, string Level, string RatePercent, bool AppliesToShipping);
