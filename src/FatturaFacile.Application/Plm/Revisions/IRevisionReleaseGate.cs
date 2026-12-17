// <copyright file="IRevisionReleaseGate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Plm.Revisions;

/// <summary>The extra conditions of a release, such as the approval of the technical documents.</summary>
public interface IRevisionReleaseGate
{
    /// <summary>Fails when the revision cannot be released.</summary>
    /// <param name="revisionId">The revision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task EnsureReleasableAsync(Guid revisionId, CancellationToken cancellationToken);
}
