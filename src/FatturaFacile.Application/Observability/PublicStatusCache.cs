// <copyright file="PublicStatusCache.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>Keeps the public status page of this instance for a short time.</summary>
public sealed class PublicStatusCache
{
    private volatile Tuple<PublicStatusDto, DateTime>? _entry;

    /// <summary>The cached page.</summary>
    /// <param name="now">The current instant.</param>
    /// <returns>The page, or <see langword="null"/> when missing or expired.</returns>
    public PublicStatusDto? Get(DateTime now) => _entry is { } entry && now < entry.Item2 ? entry.Item1 : null;

    /// <summary>Stores a page.</summary>
    /// <param name="page">The page.</param>
    /// <param name="expiresAt">When it expires.</param>
    public void Set(PublicStatusDto page, DateTime expiresAt) => _entry = Tuple.Create(page, expiresAt);

    /// <summary>Drops the page.</summary>
    public void Clear() => _entry = null;
}
