// <copyright file="IAssistantReadOnlyRunner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Assistant;

/// <summary>
/// Executes a catalogue query inside a read-only database transaction and always rolls it back,
/// ensuring the database itself refuses any accidental write.
/// </summary>
public interface IAssistantReadOnlyRunner
{
    /// <summary>
    /// Runs an asynchronous query delegate inside a read-only transaction and rolls it back.
    /// </summary>
    /// <typeparam name="TResult">The result type.</typeparam>
    /// <param name="query">The query delegate to execute.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query result.</returns>
    public Task<TResult> RunAsync<TResult>(Func<CancellationToken, Task<TResult>> query, CancellationToken cancellationToken);
}
