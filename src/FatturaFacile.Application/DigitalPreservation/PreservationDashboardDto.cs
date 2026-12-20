// <copyright file="PreservationDashboardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>The figures of the digital preservation of a company.</summary>
/// <param name="BatchesTotal">How many batches there are.</param>
/// <param name="DraftBatches">How many are still drafts.</param>
/// <param name="SealedBatches">How many are sealed and not yet dispatched.</param>
/// <param name="DispatchedBatches">How many were handed to the conservator.</param>
/// <param name="ItemsTotal">How many documents the batches keep.</param>
/// <param name="TotalBytes">How many bytes the batches keep.</param>
/// <param name="LastBatchNumber">The number of the batch sealed last.</param>
/// <param name="LastSealedAt">When a batch was sealed last.</param>
/// <param name="LastDispatchedAt">When a batch was dispatched last.</param>
/// <param name="ChecksTotal">How many periodic checks ran.</param>
/// <param name="ChecksFailed">How many of them failed.</param>
/// <param name="LastCheckAt">When the last periodic check ran.</param>
/// <param name="LastCheckPassed">Whether the last periodic check passed.</param>
/// <param name="Jurisdiction">The regime of the configuration.</param>
/// <param name="Provider">The conservator of the configuration.</param>
/// <param name="IsActive">Whether the digital preservation is active.</param>
/// <param name="ActiveDossierVersion">The version of the procedure dossier in force.</param>
/// <param name="DraftDossiers">How many dossiers wait for approval.</param>
public sealed record PreservationDashboardDto(
    int BatchesTotal,
    int DraftBatches,
    int SealedBatches,
    int DispatchedBatches,
    int ItemsTotal,
    long TotalBytes,
    string? LastBatchNumber,
    DateTime? LastSealedAt,
    DateTime? LastDispatchedAt,
    int ChecksTotal,
    int ChecksFailed,
    DateTime? LastCheckAt,
    bool? LastCheckPassed,
    string Jurisdiction,
    string Provider,
    bool IsActive,
    int? ActiveDossierVersion,
    int DraftDossiers);
