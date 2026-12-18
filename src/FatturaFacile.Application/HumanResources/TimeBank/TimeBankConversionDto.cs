// <copyright file="TimeBankConversionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.TimeBank;

/// <summary>The result of converting the overtime of a month into time off credit.</summary>
/// <param name="Month">The month, as yyyy-MM.</param>
/// <param name="CreditedMinutes">The minutes credited by this run.</param>
/// <param name="CappedMinutes">The minutes the cap of the employee kept out.</param>
/// <param name="Entries">The lines written.</param>
public sealed record TimeBankConversionDto(string Month, int CreditedMinutes, int CappedMinutes, IReadOnlyList<TimeBankEntryDto> Entries);
