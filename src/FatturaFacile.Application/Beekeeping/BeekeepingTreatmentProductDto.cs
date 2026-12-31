// <copyright file="BeekeepingTreatmentProductDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// A veterinary product and its proposed withdrawal.
/// </summary>
/// <param name="Value">The product code.</param>
/// <param name="Substance">The active substance.</param>
/// <param name="WithdrawalDays">The default withdrawal days.</param>
public sealed record BeekeepingTreatmentProductDto(string Value, string Substance, int WithdrawalDays);
