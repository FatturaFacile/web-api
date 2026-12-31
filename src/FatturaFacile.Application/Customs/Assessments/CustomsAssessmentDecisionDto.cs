// <copyright file="CustomsAssessmentDecisionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>An archived assessment decision; the storage paths stay inside.</summary>
public sealed record CustomsAssessmentDecisionDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the declaration.</summary>
    public Guid? DeclarationId { get; init; }

    /// <summary>Gets the movement reference number.</summary>
    public string Mrn { get; init; } = string.Empty;

    /// <summary>Gets the version.</summary>
    public int Version { get; init; }

    /// <summary>Gets the document type.</summary>
    public string DocumentType { get; init; } = string.Empty;

    /// <summary>Gets the direction.</summary>
    public string Direction { get; init; } = string.Empty;

    /// <summary>Gets the day of the document.</summary>
    public DateOnly DocumentDate { get; init; }

    /// <summary>Gets the declaration number of the trader.</summary>
    public string? TraderDeclarationNumber { get; init; }

    /// <summary>Gets the duty assessed.</summary>
    public decimal DutyAmount { get; init; }

    /// <summary>Gets the VAT assessed.</summary>
    public decimal VatAmount { get; init; }

    /// <summary>Gets the VAT base.</summary>
    public decimal VatBaseAmount { get; init; }

    /// <summary>Gets the VAT rate.</summary>
    public decimal? VatRate { get; init; }

    /// <summary>Gets a value indicating whether the amount is not collected.</summary>
    public bool AmountNotCharged { get; init; }

    /// <summary>Gets the SHA-256 of the XML.</summary>
    public string XmlSha256 { get; init; } = string.Empty;

    /// <summary>Gets the outcome of the signature check.</summary>
    public string SignatureStatus { get; init; } = string.Empty;

    /// <summary>Gets the verification record as a JSON object.</summary>
    public string? SignatureReport { get; init; }

    /// <summary>Gets the channel.</summary>
    public string Gateway { get; init; } = string.Empty;

    /// <summary>Gets when the decision was archived.</summary>
    public DateTime RetrievedAt { get; init; }

    /// <summary>Gets the ledger state.</summary>
    public CustomsLedgerPostingDto? LedgerPosting { get; init; }
}
