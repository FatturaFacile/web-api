// <copyright file="PublicInvoiceDetailDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Integrations.PublicApi;

/// <summary>One sales document with its lines, payment schedule and SDI transmission.</summary>
public sealed record PublicInvoiceDetailDto : PublicInvoiceDto
{
    /// <summary>Initializes a new instance of the <see cref="PublicInvoiceDetailDto"/> class.</summary>
    /// <param name="summary">The listed fields.</param>
    public PublicInvoiceDetailDto(PublicInvoiceDto summary)
        : base(summary)
    {
    }

    /// <summary>Gets the fiscal document type.</summary>
    public string? DocumentType { get; init; }

    /// <summary>Gets or initializes a value indicating whether the VAT is paid to the tax office.</summary>
    public bool SplitPayment { get; init; }

    /// <summary>Gets or initializes a value indicating whether the reverse charge applies.</summary>
    public bool ReverseCharge { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the lines.</summary>
    public IReadOnlyList<PublicInvoiceLineDto> Lines { get; init; } = [];

    /// <summary>Gets the payment schedule.</summary>
    public IReadOnlyList<PublicInstallmentDto> Installments { get; init; } = [];

    /// <summary>Gets the latest SDI transmission.</summary>
    public PublicSdiDto? Sdi { get; init; }
}
