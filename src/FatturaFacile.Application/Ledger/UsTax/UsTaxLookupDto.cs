// <copyright file="UsTaxLookupDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// The sales tax that applies to a place on a day (Laravel "UsTaxController@lookup").
/// </summary>
/// <param name="State">The state code, sent or derived from the ZIP code.</param>
/// <param name="Zip">The ZIP code that was sent.</param>
/// <param name="Date">The day of the lookup.</param>
/// <param name="CombinedRatePercent">The sum of the rates, with four decimals.</param>
/// <param name="Nexus">Whether the tenant has a nexus in the state on the day.</param>
/// <param name="Jurisdictions">The jurisdictions that apply, state first.</param>
public sealed record UsTaxLookupDto(string State, string? Zip, string Date, string CombinedRatePercent, bool Nexus, IReadOnlyList<UsTaxLookupRateDto> Jurisdictions);
