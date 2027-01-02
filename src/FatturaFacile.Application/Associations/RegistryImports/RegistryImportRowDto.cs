// <copyright file="RegistryImportRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.RegistryImports;

/// <summary>One analysed row of the file.</summary>
/// <param name="Row">The number of the row, the header excluded.</param>
/// <param name="Data">The values read, by column.</param>
/// <param name="Errors">Why the row cannot be imported.</param>
/// <param name="Duplicate">The possible duplicate.</param>
public sealed record RegistryImportRowDto(int Row, IReadOnlyDictionary<string, string> Data, IReadOnlyList<string> Errors, RegistryImportDuplicateDto? Duplicate);
