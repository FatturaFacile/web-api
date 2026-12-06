// <copyright file="IPrivacyArtifactStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Privacy.Governance;

/// <summary>
/// Stores the generated privacy artifacts (the portable data packages).
/// </summary>
public interface IPrivacyArtifactStore
{
    /// <summary>
    /// Saves an artifact, replacing the one at the same path.
    /// </summary>
    /// <param name="path">The relative storage path.</param>
    /// <param name="content">The content.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the artifact is stored.</returns>
    public Task SaveAsync(string path, byte[] content, CancellationToken cancellationToken);

    /// <summary>
    /// Reads an artifact.
    /// </summary>
    /// <param name="path">The relative storage path.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The content, or <see langword="null"/> when there is no artifact at the path.</returns>
    public Task<byte[]?> ReadAsync(string path, CancellationToken cancellationToken);
}
