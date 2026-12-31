// <copyright file="FiscalDriverOptionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>A driver offered by the forms.</summary>
/// <param name="Value">The driver.</param>
/// <param name="LabelKey">The translation key.</param>
/// <param name="Countries">The countries served.</param>
/// <param name="PayloadFormat">The payload format.</param>
public sealed record FiscalDriverOptionDto(string Value, string LabelKey, IReadOnlyList<string> Countries, string PayloadFormat);
