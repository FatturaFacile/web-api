// <copyright file="NoteStructureDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The sections and tables of the notes of a standard.</summary>
/// <param name="Sections">The narrative section keys.</param>
/// <param name="Tables">The table names.</param>
public sealed record NoteStructureDto(IReadOnlyList<string> Sections, IReadOnlyList<string> Tables);
