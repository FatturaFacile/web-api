// <copyright file="MigrationManifestEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DataMigration;

/// <summary>One record a commit created.</summary>
/// <param name="Kind">The record kind, one of <see cref="MigrationRecordKinds"/>.</param>
/// <param name="Id">The record.</param>
/// <param name="Amount">The open amount of an open item, to detect later settlements.</param>
public sealed record MigrationManifestEntry(string Kind, Guid Id, decimal? Amount = null);
