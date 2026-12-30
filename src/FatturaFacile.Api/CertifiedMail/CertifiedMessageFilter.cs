// <copyright file="CertifiedMessageFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.CertifiedMail;

/// <summary>
/// Query string of the certified inbox.
/// </summary>
public sealed class CertifiedMessageFilter
{
    /// <summary>Gets the filter: mailbox.</summary>
    [FromQuery(Name = "account_id")]
    public string? AccountId { get; init; }

    /// <summary>Gets the filter: direction.</summary>
    [FromQuery(Name = "direction")]
    public string? Direction { get; init; }

    /// <summary>Gets the filter: provider type.</summary>
    [FromQuery(Name = "provider_type")]
    public string? ProviderType { get; init; }

    /// <summary>Gets the filter: kind of act.</summary>
    [FromQuery(Name = "act_category")]
    public string? ActCategory { get; init; }

    /// <summary>Gets the filter: traffic light.</summary>
    [FromQuery(Name = "urgency_level")]
    public string? UrgencyLevel { get; init; }

    /// <summary>Gets the filter: triage status.</summary>
    [FromQuery(Name = "triage_status")]
    public string? TriageStatus { get; init; }

    /// <summary>Gets the filter: preservation state.</summary>
    [FromQuery(Name = "preservation_state")]
    public string? PreservationState { get; init; }

    /// <summary>Gets the filter: signature verdict.</summary>
    [FromQuery(Name = "signature_status")]
    public string? SignatureStatus { get; init; }

    /// <summary>Gets the filter: person in charge.</summary>
    [FromQuery(Name = "assigned_user_id")]
    public string? AssignedUserId { get; init; }

    /// <summary>Gets the filter: linked record type.</summary>
    [FromQuery(Name = "linked_entity_type")]
    public string? LinkedEntityType { get; init; }

    /// <summary>Gets the filter: linked record.</summary>
    [FromQuery(Name = "linked_entity_id")]
    public string? LinkedEntityId { get; init; }

    /// <summary>Gets the filter: first delivery day.</summary>
    [FromQuery(Name = "date_from")]
    public string? DateFrom { get; init; }

    /// <summary>Gets the filter: last delivery day.</summary>
    [FromQuery(Name = "date_to")]
    public string? DateTo { get; init; }

    /// <summary>Gets the filter: only escalated.</summary>
    [FromQuery(Name = "escalated")]
    public string? Escalated { get; init; }

    /// <summary>Gets the filter: only without a valid signature.</summary>
    [FromQuery(Name = "unverified_signature")]
    public string? UnverifiedSignature { get; init; }

    /// <summary>Gets the filter: text searched.</summary>
    [FromQuery(Name = "q")]
    public string? Search { get; init; }

    /// <summary>Gets the filter: sort expression.</summary>
    [FromQuery(Name = "sort")]
    public string? Sort { get; init; }

    /// <summary>Gets the filter: the page, from 1.</summary>
    [FromQuery(Name = "page")]
    public string? Page { get; init; }

    /// <summary>Gets the filter: the page size, at most 100.</summary>
    [FromQuery(Name = "per_page")]
    public string? PerPage { get; init; }
}
