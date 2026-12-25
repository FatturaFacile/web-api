// <copyright file="InternalTransferDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MultiBranch;

/// <summary>An internal transfer invoice between separate activities.</summary>
public sealed record InternalTransferDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string DocumentNumber { get; init; } = string.Empty;

    /// <summary>Gets the FatturaPA document type, always "TD27".</summary>
    public string DocumentTypeCode { get; init; } = string.Empty;

    /// <summary>Gets the date.</summary>
    public DateOnly TransferDate { get; init; }

    /// <summary>Gets the transferring activity.</summary>
    public Guid FromActivityId { get; init; }

    /// <summary>Gets the code of the transferring activity.</summary>
    public string? FromActivityCode { get; init; }

    /// <summary>Gets the receiving activity.</summary>
    public Guid ToActivityId { get; init; }

    /// <summary>Gets the code of the receiving activity.</summary>
    public string? ToActivityCode { get; init; }

    /// <summary>Gets the issuing branch.</summary>
    public Guid? BranchId { get; init; }

    /// <summary>Gets the description.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Gets the taxable amount.</summary>
    public decimal TaxableAmount { get; init; }

    /// <summary>Gets the VAT rate.</summary>
    public decimal VatRate { get; init; }

    /// <summary>Gets the VAT.</summary>
    public decimal VatAmount { get; init; }

    /// <summary>Gets the deductible percentage.</summary>
    public decimal DeductionPercentage { get; init; }

    /// <summary>Gets the deductible VAT.</summary>
    public decimal DeductibleVat { get; init; }

    /// <summary>Gets when the invoice was issued.</summary>
    public DateTime? CreatedAt { get; init; }
}
