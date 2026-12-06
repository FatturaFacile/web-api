// <copyright file="SbcCpqQuoteDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.BoundedContext.Quotes;

/// <summary>
/// A CPQ quote, as the sales bounded context API returns it.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="TenantId">The tenant that owns the record.</param>
/// <param name="ParentQuoteId">The parent quote identifier.</param>
/// <param name="DossierId">The dossier identifier.</param>
/// <param name="OpportunityId">The opportunity identifier.</param>
/// <param name="QuoteNumber">The quote number.</param>
/// <param name="VersionNumber">The version number.</param>
/// <param name="Title">The title.</param>
/// <param name="ValidUntil">The valid until.</param>
/// <param name="Currency">The currency.</param>
/// <param name="PaymentTermsCode">The payment terms code.</param>
/// <param name="Lines">The lines.</param>
/// <param name="TotalNet">The total net.</param>
/// <param name="TotalTax">The total tax.</param>
/// <param name="TotalGross">The total gross.</param>
/// <param name="SignatureStandard">The signature standard.</param>
/// <param name="SignatureStatus">The signature status.</param>
/// <param name="SignatureAuditTrail">The signature audit trail.</param>
/// <param name="ConvertedOrderId">The converted order identifier.</param>
/// <param name="ConvertedInvoiceId">The converted invoice identifier.</param>
/// <param name="Status">The status.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The time of the last change.</param>
public sealed record SbcCpqQuoteDto(
    Guid Id,
    Guid? TenantId,
    Guid? ParentQuoteId,
    Guid? DossierId,
    Guid? OpportunityId,
    string QuoteNumber,
    int VersionNumber,
    string Title,
    DateOnly? ValidUntil,
    string Currency,
    string PaymentTermsCode,
    [property: JsonConverter(typeof(RawJsonStringConverter))] string? Lines,
    [property: FixedScaleDecimal(2)] decimal TotalNet,
    [property: FixedScaleDecimal(2)] decimal TotalTax,
    [property: FixedScaleDecimal(2)] decimal TotalGross,
    string SignatureStandard,
    string SignatureStatus,
    [property: JsonConverter(typeof(RawJsonStringConverter))] string? SignatureAuditTrail,
    Guid? ConvertedOrderId,
    Guid? ConvertedInvoiceId,
    string Status,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
