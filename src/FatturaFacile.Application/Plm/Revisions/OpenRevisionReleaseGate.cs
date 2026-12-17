// <copyright file="OpenRevisionReleaseGate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Plm.Revisions;

/// <summary>The default gate: no extra condition.</summary>
public sealed class OpenRevisionReleaseGate : IRevisionReleaseGate
{
    /// <inheritdoc/>
    public Task EnsureReleasableAsync(Guid revisionId, CancellationToken cancellationToken) => Task.CompletedTask;
}
