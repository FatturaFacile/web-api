// <copyright file="Gs1Definition.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Scanning.Decoding;

/// <summary>
/// The format of a GS1 application identifier.
/// </summary>
/// <param name="Kind">numeric, alnum, date or measure.</param>
/// <param name="Length">The fixed length, if any.</param>
/// <param name="Max">The maximum length.</param>
/// <param name="Key">The name of the value.</param>
/// <param name="Unit">The unit of measure, if any.</param>
public sealed record Gs1Definition(string Kind, int? Length, int Max, string Key, string? Unit);
