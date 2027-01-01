// <copyright file="GetCrmDuplicatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>
/// The duplicates: the candidates found at capture, or (with an entity or identifiers) the contacts or leads that
/// match or share identifiers.
/// </summary>
public sealed record GetCrmDuplicatesQuery : IQuery<CrmDuplicatesDto>
{
    /// <summary>Gets the state of the candidates.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the lead of the candidates.</summary>
    public Guid? LeadId { get; init; }

    /// <summary>Gets the match type of the candidates.</summary>
    public string? MatchType { get; init; }

    /// <summary>Gets the entity searched.</summary>
    public string? Entity { get; init; }

    /// <summary>Gets the VAT number searched.</summary>
    public string? VatNumber { get; init; }

    /// <summary>Gets the fiscal code searched.</summary>
    public string? FiscalCode { get; init; }

    /// <summary>Gets the email searched.</summary>
    public string? Email { get; init; }

    /// <summary>Gets the phone searched.</summary>
    public string? Phone { get; init; }

    /// <summary>Gets the page of candidates.</summary>
    public int? Page { get; init; }
}
