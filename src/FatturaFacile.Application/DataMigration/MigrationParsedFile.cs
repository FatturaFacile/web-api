// <copyright file="MigrationParsedFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DataMigration;

/// <summary>The content of an uploaded file.</summary>
/// <param name="HeadersByEntity">The columns of every entity found.</param>
/// <param name="Rows">The rows.</param>
/// <param name="SkippedDocuments">The documents that could not be read.</param>
public sealed record MigrationParsedFile(
    IReadOnlyDictionary<string, IReadOnlyList<string>> HeadersByEntity,
    IReadOnlyList<MigrationSourceRow> Rows,
    IReadOnlyList<string> SkippedDocuments);
