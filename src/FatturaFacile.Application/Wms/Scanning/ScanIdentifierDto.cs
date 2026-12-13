// <copyright file="ScanIdentifierDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// A GS1 application identifier.
/// </summary>
/// <param name="Ai">The identifier.</param>
/// <param name="Key">The name of the value.</param>
/// <param name="Kind">The kind of value.</param>
/// <param name="Unit">The unit of measure.</param>
public sealed record ScanIdentifierDto(string Ai, string Key, string Kind, string? Unit);
