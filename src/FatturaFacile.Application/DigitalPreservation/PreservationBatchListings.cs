// <copyright file="PreservationBatchListings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.DigitalPreservation;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>The grid columns of the lists of the digital preservation batches.</summary>
public static class PreservationBatchListings
{
    /// <summary>Gets the columns of the batches.</summary>
    public static GridColumnMap<PreservationBatch> Batches { get; } = new GridColumnMap<PreservationBatch>()
        .Add("id", x => x.Id)
        .Add("batch_number", x => x.BatchNumber)
        .Add("jurisdiction", x => x.Jurisdiction)
        .Add("status", x => x.Status)
        .Add("document_category", x => x.DocumentCategory)
        .Add("period_from", x => x.PeriodFrom)
        .Add("period_to", x => x.PeriodTo)
        .Add("merkle_root_sha256", x => x.MerkleRootSha256)
        .Add("external_conservator_id", x => x.ExternalConservatorId)
        .Add("sealed_at", x => x.SealedAt)
        .Add("dispatched_at", x => x.DispatchedAt)
        .Add("created_at", x => x.CreatedAt);
}
