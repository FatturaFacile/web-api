// <copyright file="LoadedBatch.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DigitalPreservation;
using FatturaFacile.Domain.DocumentTrust;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>A batch with the preservation package that holds its documents.</summary>
/// <param name="Batch">The batch.</param>
/// <param name="Package">The package.</param>
public sealed record LoadedBatch(PreservationBatch Batch, PreservationPackage Package)
{
    /// <summary>Gets a value indicating whether the batch is sealed or dispatched.</summary>
    public bool IsSealed => !string.Equals(Batch.Status, PreservationBatchStatuses.Draft, StringComparison.Ordinal);

    /// <summary>Requires the batch to be sealed.</summary>
    /// <returns>The same batch.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ConflictException">The batch is still a draft.</exception>
    public LoadedBatch RequireSealed() => IsSealed ? this : throw BatchErrors.NotSealed();
}
