// <copyright file="RunByAgreementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>The part of a run of one agreement.</summary>
public sealed record RunByAgreementDto
{
    /// <summary>Gets the agreement.</summary>
    public Guid AgreementId { get; init; }

    /// <summary>Gets the contract code.</summary>
    public string ContractCode { get; init; } = string.Empty;

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the recipient entity.</summary>
    public Guid RecipientTenantId { get; init; }

    /// <summary>Gets the name of the recipient.</summary>
    public string? RecipientName { get; init; }

    /// <summary>Gets the driver share in percent.</summary>
    public decimal SharePct { get; init; }

    /// <summary>Gets the mark-up percentage.</summary>
    public decimal MarkupPct { get; init; }

    /// <summary>Gets the excluded costs.</summary>
    public string Excluded { get; init; } = string.Empty;

    /// <summary>Gets the costs without mark-up.</summary>
    public string Passthrough { get; init; } = string.Empty;

    /// <summary>Gets the base of the mark-up.</summary>
    public string Eligible { get; init; } = string.Empty;

    /// <summary>Gets the mark-up.</summary>
    public string Markup { get; init; } = string.Empty;

    /// <summary>Gets the amount to invoice.</summary>
    public string Recharge { get; init; } = string.Empty;
}
