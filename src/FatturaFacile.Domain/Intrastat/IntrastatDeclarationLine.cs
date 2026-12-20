// <copyright file="IntrastatDeclarationLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Intrastat;

/// <summary>A line of an INTRASTAT declaration ("intrastat_declaration_lines").</summary>
public sealed class IntrastatDeclarationLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the declaration.</summary>
    public Guid DeclarationId { get; set; }

    /// <summary>Gets or sets the section (1-4), see <see cref="IntrastatSections"/>.</summary>
    public int Section { get; set; }

    /// <summary>Gets or sets the progressive number of the line in its section.</summary>
    public int LineNumber { get; set; }

    /// <summary>Gets or sets the country of the partner.</summary>
    public string? PartnerCountryCode { get; set; }

    /// <summary>Gets or sets the VAT number of the partner.</summary>
    public string? PartnerVatNumber { get; set; }

    /// <summary>Gets or sets the amount in euro.</summary>
    public long? AmountEur { get; set; }

    /// <summary>Gets or sets the amount in the currency of the invoice.</summary>
    public long? AmountCurrency { get; set; }

    /// <summary>Gets or sets the first part of the nature of the transaction.</summary>
    public string? TransactionNatureA { get; set; }

    /// <summary>Gets or sets the second part of the nature of the transaction.</summary>
    public string? TransactionNatureB { get; set; }

    /// <summary>Gets or sets the CN8 code of the goods.</summary>
    public string? Cn8Code { get; set; }

    /// <summary>Gets or sets the net mass in kilograms.</summary>
    public long? NetMassKg { get; set; }

    /// <summary>Gets or sets the supplementary units.</summary>
    public long? SupplementaryUnits { get; set; }

    /// <summary>Gets or sets the statistical value in euro.</summary>
    public long? StatisticalValueEur { get; set; }

    /// <summary>Gets or sets the delivery terms.</summary>
    public string? DeliveryTerms { get; set; }

    /// <summary>Gets or sets the mode of transport.</summary>
    public string? TransportMode { get; set; }

    /// <summary>Gets or sets the country of the goods.</summary>
    public string? GoodsCountryCode { get; set; }

    /// <summary>Gets or sets the country of origin.</summary>
    public string? OriginCountryCode { get; set; }

    /// <summary>Gets or sets the province.</summary>
    public string? ProvinceCode { get; set; }

    /// <summary>Gets or sets the number of the invoice.</summary>
    public string? InvoiceNumber { get; set; }

    /// <summary>Gets or sets the date of the invoice.</summary>
    public DateOnly? InvoiceDate { get; set; }

    /// <summary>Gets or sets the CPA code of the service.</summary>
    public string? ServiceCode { get; set; }

    /// <summary>Gets or sets the way the service is supplied.</summary>
    public string? SupplyMode { get; set; }

    /// <summary>Gets or sets the way the service is paid.</summary>
    public string? PaymentMethod { get; set; }

    /// <summary>Gets or sets the country of payment.</summary>
    public string? PaymentCountryCode { get; set; }

    /// <summary>Gets or sets the corrected month.</summary>
    public int? CorrectedMonth { get; set; }

    /// <summary>Gets or sets the corrected quarter.</summary>
    public int? CorrectedQuarter { get; set; }

    /// <summary>Gets or sets the corrected year.</summary>
    public int? CorrectedYear { get; set; }

    /// <summary>Gets or sets the sign of a correction ("+" or "-").</summary>
    public string? Sign { get; set; }

    /// <summary>Gets or sets the customs section of the corrected line.</summary>
    public string? CorrectedCustomsSection { get; set; }

    /// <summary>Gets or sets the protocol year of the corrected line.</summary>
    public int? CorrectedProtocolYear { get; set; }

    /// <summary>Gets or sets the protocol number of the corrected line.</summary>
    public string? CorrectedProtocolNumber { get; set; }

    /// <summary>Gets or sets the number of the corrected line.</summary>
    public int? CorrectedLineNumber { get; set; }

    /// <summary>Gets or sets a value indicating whether the line cancels a line of an earlier declaration.</summary>
    public bool IsCancellation { get; set; }

    /// <summary>Gets or sets the documents the line comes from, as a JSON array.</summary>
    public string? SourceDocuments { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
