// <copyright file="FileSystemPrivacyArtifactStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Privacy.Governance;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure.Privacy;

/// <summary>
/// Stores the privacy artifacts on the local file system, below the configured directory
/// ("Privacy:Governance:ArtifactDirectory", by default "App_Data/privacy" next to the application).
/// </summary>
/// <param name="options">The privacy governance settings.</param>
public sealed class FileSystemPrivacyArtifactStore(IOptions<PrivacyGovernanceOptions> options) : IPrivacyArtifactStore
{
    /// <inheritdoc/>
    public Task SaveAsync(string path, byte[] content, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(content);
        var full = Resolve(path);
        _ = Directory.CreateDirectory(Path.GetDirectoryName(full)!);
        return File.WriteAllBytesAsync(full, content, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<byte[]?> ReadAsync(string path, CancellationToken cancellationToken)
    {
        var full = Resolve(path);
        return File.Exists(full) ? await File.ReadAllBytesAsync(full, cancellationToken).ConfigureAwait(false) : null;
    }

    private string Resolve(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        var configured = options.Value.ArtifactDirectory;
        var root = Path.GetFullPath(string.IsNullOrWhiteSpace(configured) ? Path.Combine(AppContext.BaseDirectory, "App_Data", "privacy") : configured);
        var full = Path.GetFullPath(Path.Combine(root, path));
        return full.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.Ordinal)
            ? full
            : throw new InvalidOperationException("The artifact path leaves the storage directory.");
    }
}
