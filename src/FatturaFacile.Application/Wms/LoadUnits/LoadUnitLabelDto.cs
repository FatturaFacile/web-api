// <copyright file="LoadUnitLabelDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// A rendered load unit label.
/// </summary>
/// <param name="Format">The format.</param>
/// <param name="Payload">The printed data.</param>
/// <param name="Zpl">The ZPL program.</param>
/// <param name="Html">The HTML page.</param>
/// <param name="Pdf">The PDF bytes, for the pdf format.</param>
public sealed record LoadUnitLabelDto(string Format, LoadUnitLabelPayload Payload, string Zpl, string Html, ReadOnlyMemory<byte>? Pdf);
