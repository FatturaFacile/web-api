// <copyright file="CpqModifiedRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quoting.Compare;

/// <summary>
/// A section or a line present in both revisions whose fields differ.
/// </summary>
/// <param name="Key">The origin of the row, which identifies it across revisions.</param>
/// <param name="Label">The description or title of the row.</param>
/// <param name="Changes">The changed fields by name.</param>
public sealed record CpqModifiedRowDto(string Key, string Label, IReadOnlyDictionary<string, CpqFieldChangeDto> Changes);
