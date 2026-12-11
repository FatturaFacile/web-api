// <copyright file="FakeQuoteDocumentStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Quoting.Documents;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// An <see cref="IQuoteDocumentStore"/> that keeps the documents in a dictionary.
/// </summary>
public sealed class FakeQuoteDocumentStore : IQuoteDocumentStore
{
    [SuppressMessage("Design", "MA0016:Prefer using collection abstraction instead of implementation", Justification = "The tests read and write the concrete dictionary.")]
    public Dictionary<string, byte[]> Files { get; } = [with(StringComparer.Ordinal)];

    public Task SaveAsync(string path, byte[] content, CancellationToken cancellationToken)
    {
        Files[path] = content;
        return Task.CompletedTask;
    }

    public Task<byte[]?> ReadAsync(string path, CancellationToken cancellationToken) =>
        Task.FromResult(Files.TryGetValue(path, out var content) ? content : null);
}
