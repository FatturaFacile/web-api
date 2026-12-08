// <copyright file="ItalianVatVentilatedTakingsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ItalianVat.Registers;

namespace FatturaFacile.Application.ItalianVat.Receipts;

/// <summary>
/// The ventilation and the register lines it wrote.
/// </summary>
/// <param name="Ventilation">The ventilation.</param>
/// <param name="Entries">One line per rate.</param>
public sealed record ItalianVatVentilatedTakingsDto(ItalianVatVentilationDto Ventilation, IReadOnlyList<ItalianVatRegisterEntryDto> Entries);
