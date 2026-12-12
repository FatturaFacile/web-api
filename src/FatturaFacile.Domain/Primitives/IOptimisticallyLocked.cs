// <copyright file="IOptimisticallyLocked.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Primitives;

/// <summary>
/// A row whose changes are guarded by a version used as concurrency token, so two concurrent changes cannot both be saved. It is the
/// engine agnostic replacement of the Laravel row and transaction locks: the persistence layer raises the version on every change.
/// </summary>
public interface IOptimisticallyLocked
{
    /// <summary>Gets the version of the stored row.</summary>
    public int LockVersion { get; }
}
