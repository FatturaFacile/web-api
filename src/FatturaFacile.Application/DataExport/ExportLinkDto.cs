// <copyright file="ExportLinkDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DataExport;

/// <summary>A signed download link.</summary>
/// <param name="Url">The path of the file, with its signature.</param>
/// <param name="ExpiresInMinutes">How long it works.</param>
public sealed record ExportLinkDto(string Url, int ExpiresInMinutes);
