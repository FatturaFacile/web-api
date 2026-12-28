// <copyright file="RunLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>An audit line of a run.</summary>
public sealed record RunLineDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the agreement.</summary>
    public Guid AgreementId { get; init; }

    /// <summary>Gets the recipient entity.</summary>
    public Guid RecipientTenantId { get; init; }

    /// <summary>Gets the treatment.</summary>
    public string CostClassification { get; init; } = string.Empty;

    /// <summary>Gets the treatment before the override.</summary>
    public string? OriginalClassification { get; init; }

    /// <summary>Gets the audit note.</summary>
    public string? OverrideNote { get; init; }

    /// <summary>Gets the whole cost.</summary>
    public string RawAmount { get; init; } = string.Empty;

    /// <summary>Gets the share in percent.</summary>
    public string DriverSharePct { get; init; } = string.Empty;

    /// <summary>Gets the part of the recipient.</summary>
    public string AllocatedBaseAmount { get; init; } = string.Empty;

    /// <summary>Gets the mark-up percentage.</summary>
    public string MarkupPct { get; init; } = string.Empty;

    /// <summary>Gets the mark-up.</summary>
    public string MarkupAmount { get; init; } = string.Empty;

    /// <summary>Gets the charged amount.</summary>
    public string TotalLineAmount { get; init; } = string.Empty;

    /// <summary>Gets the kind of the source.</summary>
    public string? SourceReferenceType { get; init; }

    /// <summary>Gets the source.</summary>
    public string? SourceReferenceId { get; init; }

    /// <summary>Gets the description.</summary>
    public string? SourceDescription { get; init; }

    /// <summary>Gets the ledger account.</summary>
    public string? AccountCode { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>Gets the posting date.</summary>
    public DateOnly? PostingDate { get; init; }

    /// <summary>Gets the benefit test evidence.</summary>
    public JsonElement? BenefitTestEvidence { get; init; }
}
