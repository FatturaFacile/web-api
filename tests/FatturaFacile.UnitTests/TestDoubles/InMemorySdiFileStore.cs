// <copyright file="InMemorySdiFileStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sdi.Common;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// Keeps the SDI files in memory.
/// </summary>
public sealed class InMemorySdiFileStore : ISdiFileStore
{
    public IDictionary<string, string> Files { get; } = new Dictionary<string, string>(StringComparer.Ordinal);

    public Task SaveAsync(string path, string content, CancellationToken cancellationToken)
    {
        Files[path] = content;
        return Task.CompletedTask;
    }

    public Task<string?> ReadAsync(string path, CancellationToken cancellationToken) =>
        Task.FromResult(Files.TryGetValue(path, out var content) ? content : null);
}
