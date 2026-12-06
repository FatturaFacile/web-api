// <copyright file="InMemoryRfqFileStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// An RFQ file store that keeps the files in a dictionary.
/// </summary>
public sealed class InMemoryRfqFileStore : IRfqFileStore
{
    public IDictionary<string, byte[]> Files { get; } = new Dictionary<string, byte[]>(StringComparer.Ordinal);

    public Task SaveAsync(string path, byte[] content, CancellationToken cancellationToken)
    {
        Files[path] = content;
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
