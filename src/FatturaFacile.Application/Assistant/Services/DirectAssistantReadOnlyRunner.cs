// <copyright file="DirectAssistantReadOnlyRunner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Assistant.Services;

/// <summary>
/// Default <see cref="IAssistantReadOnlyRunner"/> when no database-enforced read-only runner is registered.
/// </summary>
internal sealed class DirectAssistantReadOnlyRunner : IAssistantReadOnlyRunner
{
    /// <inheritdoc/>
    public Task<TResult> RunAsync<TResult>(Func<CancellationToken, Task<TResult>> query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);
        return query(cancellationToken);
    }
}
