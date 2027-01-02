// <copyright file="RegistryImportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.RegistryImports;

/// <summary>An analysed import.</summary>
/// <param name="Id">The batch.</param>
/// <param name="Status">Preview or committed.</param>
/// <param name="Summary">The counts.</param>
/// <param name="Rows">The rows; empty once confirmed.</param>
public sealed record RegistryImportDto(Guid Id, string Status, RegistryImportSummaryDto Summary, IReadOnlyList<RegistryImportRowDto> Rows);
