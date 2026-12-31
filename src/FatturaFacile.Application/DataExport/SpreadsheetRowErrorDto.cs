// <copyright file="SpreadsheetRowErrorDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DataExport;

/// <summary>The rejection of one row.</summary>
/// <param name="Line">The line of the file, the header being 1.</param>
/// <param name="Messages">Why it was rejected.</param>
public sealed record SpreadsheetRowErrorDto(int Line, IReadOnlyList<string> Messages);
