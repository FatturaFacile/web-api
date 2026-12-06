// <copyright file="DsarRequestListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Privacy;

namespace FatturaFacile.Application.Privacy.Governance.Dsar;

/// <summary>
/// Listing rules of the data subject requests: the grid columns.
/// </summary>
public static class DsarRequestListing
{
    /// <summary>
    /// Gets the grid columns (the stored attributes).
    /// </summary>
    public static GridColumnMap<DsarRequest> Columns { get; } = new GridColumnMap<DsarRequest>()
        .Add("id", r => r.Id)
        .Add("request_number", r => r.RequestNumber)
        .Add("subject_type", r => r.SubjectType)
        .Add("subject_entity_id", r => r.SubjectEntityId)
        .Add("subject_email", r => r.SubjectEmail)
        .Add("subject_full_name", r => r.SubjectFullName)
        .Add("request_type", r => r.RequestType)
        .Add("received_at", r => r.ReceivedAt)
        .Add("statutory_deadline_at", r => r.StatutoryDeadlineAt)
        .Add("deadline_extended", r => r.DeadlineExtended)
        .Add("status", r => r.Status)
        .Add("identity_verified_at", r => r.IdentityVerifiedAt)
        .Add("completed_at", r => r.CompletedAt)
        .Add("package_status", r => r.PackageStatus)
        .Add("created_at", r => r.CreatedAt);
}
