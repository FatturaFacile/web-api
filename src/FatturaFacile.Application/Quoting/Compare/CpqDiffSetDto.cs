// <copyright file="CpqDiffSetDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Quoting.Compare;

/// <summary>
/// The difference of the sections or of the lines of two revisions.
/// </summary>
/// <param name="Added">The rows only in the second revision.</param>
/// <param name="Removed">The rows only in the first revision.</param>
/// <param name="Modified">The rows in both revisions whose fields differ.</param>
public sealed record CpqDiffSetDto(IReadOnlyList<JsonElement> Added, IReadOnlyList<JsonElement> Removed, IReadOnlyList<CpqModifiedRowDto> Modified);
