// <copyright file="EffectTypeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BillsPortfolio.Lookups;

/// <summary>A kind of instrument.</summary>
/// <param name="Value">The code.</param>
/// <param name="Direction">The direction.</param>
/// <param name="IsCheck">Whether it is a cheque.</param>
/// <param name="BearsStampDuty">Whether it carries stamp duty.</param>
public sealed record EffectTypeDto(string Value, string Direction, bool IsCheck, bool BearsStampDuty);
