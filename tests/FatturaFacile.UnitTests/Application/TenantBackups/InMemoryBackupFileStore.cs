// <copyright file="InMemoryBackupFileStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.TenantBackups;

namespace FatturaFacile.UnitTests.Application.TenantBackups;

/// <summary>
/// A backup file store that lives in a dictionary.
/// </summary>
public sealed class InMemoryBackupFileStore : IBackupFileStore
{
    public IDictionary<string, byte[]> Files { get; } = new Dictionary<string, byte[]>(StringComparer.Ordinal);

    public Task SaveAsync(string path, ReadOnlyMemory<byte> content, CancellationToken cancellationToken)
    {
        Files[path] = content.ToArray();
        return Task.CompletedTask;
    }

    public Task<byte[]?> ReadAsync(string path, CancellationToken cancellationToken) =>
        Task.FromResult(Files.TryGetValue(path, out var content) ? content : null);

    public Task DeleteAsync(string path, CancellationToken cancellationToken)
    {
        _ = Files.Remove(path);
        return Task.CompletedTask;
    }
}
