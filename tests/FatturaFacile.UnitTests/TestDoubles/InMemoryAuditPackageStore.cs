// <copyright file="InMemoryAuditPackageStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AuditLedger.Common;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// Keeps the export packages of the audit ledger in memory; it can be told to fail.
/// </summary>
public sealed class InMemoryAuditPackageStore : IAuditPackageStore
{
    public IDictionary<string, byte[]> Files { get; } = new Dictionary<string, byte[]>(StringComparer.Ordinal);

    public bool FailOnSave { get; set; }

    public Task SaveAsync(string path, byte[] content, CancellationToken cancellationToken)
    {
        if (FailOnSave)
        {
            throw new IOException("The disk is full.");
        }

        Files[path] = content;
        return Task.CompletedTask;
    }

    public Task<byte[]?> ReadAsync(string path, CancellationToken cancellationToken) =>
        Task.FromResult(Files.TryGetValue(path, out var content) ? content : null);
}
