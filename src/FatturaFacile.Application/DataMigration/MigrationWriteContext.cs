// <copyright file="MigrationWriteContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DataMigration;

namespace FatturaFacile.Application.DataMigration;

/// <summary>The state of one commit: what was created so far.</summary>
/// <param name="job">The job.</param>
public sealed class MigrationWriteContext(MigrationJob job)
{
    /// <summary>Gets the job.</summary>
    public MigrationJob Job { get; } = job;

    /// <summary>Gets the created records.</summary>
    public MigrationManifest Manifest { get; } = new();

    /// <summary>Gets the record every staged row created.</summary>
    public IDictionary<Guid, Guid> Imported { get; } = new Dictionary<Guid, Guid>();

    /// <summary>Gets the contacts by tax identifier and name.</summary>
    public IDictionary<string, Guid> Contacts { get; } = new Dictionary<string, Guid>(StringComparer.Ordinal);

    /// <summary>Records a created record.</summary>
    /// <param name="kind">The kind.</param>
    /// <param name="id">The record.</param>
    /// <param name="amount">The open amount of an open item.</param>
    public void Created(string kind, Guid id, decimal? amount = null) => Manifest.CreatedRecords.Add(new MigrationManifestEntry(kind, id, amount));
}
