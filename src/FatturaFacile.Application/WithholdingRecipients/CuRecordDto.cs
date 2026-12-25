// <copyright file="CuRecordDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>An annual CU or AVS record.</summary>
public sealed record CuRecordDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the recipient.</summary>
    public Guid RecipientProfileId { get; init; }

    /// <summary>Gets the name of the recipient.</summary>
    public string? RecipientName { get; init; }

    /// <summary>Gets the tax code of the recipient.</summary>
    public string? TaxCode { get; init; }

    /// <summary>Gets the tax year.</summary>
    public int TaxYear { get; init; }

    /// <summary>Gets the kind.</summary>
    public string ReturnType { get; init; } = string.Empty;

    /// <summary>Gets the CU causal.</summary>
    public string? Causal { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the gross amount.</summary>
    public decimal GrossTotal { get; init; }

    /// <summary>Gets the sums not subject to withholding.</summary>
    public decimal NonTaxableTotal { get; init; }

    /// <summary>Gets the code of the sums not subject to withholding.</summary>
    public string? NonTaxableCode { get; init; }

    /// <summary>Gets the taxable base.</summary>
    public decimal TaxableTotal { get; init; }

    /// <summary>Gets the withholding.</summary>
    public decimal WithholdingTotal { get; init; }

    /// <summary>Gets the INPS share of the recipient.</summary>
    public decimal InpsWorkerTotal { get; init; }

    /// <summary>Gets the INPS share of the company.</summary>
    public decimal InpsCompanyTotal { get; init; }

    /// <summary>Gets the Enasarco share of the agent.</summary>
    public decimal EnasarcoTotal { get; init; }

    /// <summary>Gets the AVS contributions.</summary>
    public decimal AvsTotal { get; init; }

    /// <summary>Gets the source tax.</summary>
    public decimal SourceTaxTotal { get; init; }

    /// <summary>Gets the number of compensations.</summary>
    public int SettlementCount { get; init; }

    /// <summary>Gets the state.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets when the record was generated.</summary>
    public DateTime GeneratedAt { get; init; }

    /// <summary>Gets the detail of the record.</summary>
    public JsonElement? Payload { get; init; }
}
