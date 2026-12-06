// <copyright file="ConsentLedgerListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Privacy;

namespace FatturaFacile.Application.Privacy.Governance.Consents;

/// <summary>
/// Listing rules of the consent ledger: the grid columns.
/// </summary>
public static class ConsentLedgerListing
{
    /// <summary>
    /// Gets the grid columns (the stored attributes).
    /// </summary>
    public static GridColumnMap<ConsentLedgerEntry> Columns { get; } = new GridColumnMap<ConsentLedgerEntry>()
        .Add("id", e => e.Id)
        .Add("sequence", e => e.Sequence)
        .Add("subject_type", e => e.SubjectType)
        .Add("subject_entity_id", e => e.SubjectEntityId)
        .Add("purpose_code", e => e.PurposeCode)
        .Add("consent_granted", e => e.ConsentGranted)
        .Add("policy_version", e => e.PolicyVersion)
        .Add("captured_at", e => e.CapturedAt)
        .Add("proof_channel", e => e.ProofChannel)
        .Add("created_at", e => e.CreatedAt);
}
