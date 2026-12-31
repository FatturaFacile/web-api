// <copyright file="FiscalPrinterFormOptionsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>What the forms of the module offer.</summary>
/// <param name="Drivers">The drivers.</param>
/// <param name="Countries">The countries.</param>
/// <param name="TerminalProviders">The terminal providers.</param>
/// <param name="VatDepartmentsDefault">The default RT departments.</param>
/// <param name="SwissVatRates">The Swiss rates.</param>
/// <param name="CashRoundingStep">The Swiss cash rounding step.</param>
public sealed record FiscalPrinterFormOptionsDto(IReadOnlyList<FiscalDriverOptionDto> Drivers, IReadOnlyList<string> Countries, IReadOnlyList<string> TerminalProviders, IReadOnlyDictionary<string, int> VatDepartmentsDefault, IReadOnlyList<string> SwissVatRates, decimal CashRoundingStep);
