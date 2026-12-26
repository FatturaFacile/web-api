// <copyright file="MigrationManifest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DataMigration;

/// <summary>The stored list of the records a commit created.</summary>
public sealed class MigrationManifest
{
    /// <summary>Gets the records in the order they were created.</summary>
    public IList<MigrationManifestEntry> CreatedRecords { get; init; } = [];
}
