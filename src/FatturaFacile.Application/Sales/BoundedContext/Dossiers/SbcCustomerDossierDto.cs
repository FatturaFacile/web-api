// <copyright file="SbcCustomerDossierDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.BoundedContext.Dossiers;

/// <summary>
/// A customer dossier, as the sales bounded context API returns it.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="TenantId">The tenant that owns the record.</param>
/// <param name="ParentDossierId">The parent dossier identifier.</param>
/// <param name="ContactId">The contact identifier.</param>
/// <param name="CustomerCode">The customer code.</param>
/// <param name="CompanyName">The company name.</param>
/// <param name="HierarchyRole">The hierarchy role.</param>
/// <param name="Country">The country.</param>
/// <param name="Currency">The currency.</param>
/// <param name="UidNumber">The UID number.</param>
/// <param name="VatNumber">The VAT number.</param>
/// <param name="FiscalCode">The fiscal code.</param>
/// <param name="SdiCode">The SDI code.</param>
/// <param name="PecEmail">The PEC email.</param>
/// <param name="QrIban">The QR IBAN.</param>
/// <param name="Addresses">The addresses.</param>
/// <param name="Contacts">The contacts.</param>
/// <param name="CreditLimit">The credit limit.</param>
/// <param name="CurrentExposure">The current exposure.</param>
/// <param name="OverdueBalance">The overdue balance.</param>
/// <param name="InsolvencyStatus">The insolvency status.</param>
/// <param name="RiskScore">The risk score.</param>
/// <param name="Summary360">The summary 360.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The time of the last change.</param>
public sealed record SbcCustomerDossierDto(
    Guid Id,
    Guid? TenantId,
    Guid? ParentDossierId,
    Guid? ContactId,
    string CustomerCode,
    string CompanyName,
    string HierarchyRole,
    string Country,
    string Currency,
    string? UidNumber,
    string? VatNumber,
    string? FiscalCode,
    string? SdiCode,
    string? PecEmail,
    string? QrIban,
    [property: JsonConverter(typeof(RawJsonStringConverter))] string? Addresses,
    [property: JsonConverter(typeof(RawJsonStringConverter))] string? Contacts,
    [property: FixedScaleDecimal(2)] decimal CreditLimit,
    [property: FixedScaleDecimal(2)] decimal CurrentExposure,
    [property: FixedScaleDecimal(2)] decimal OverdueBalance,
    string InsolvencyStatus,
    int RiskScore,
    [property: JsonPropertyName("summary_360"), JsonConverter(typeof(RawJsonStringConverter))] string? Summary360,
    DateTime? CreatedAt,
    DateTime? UpdatedAt)
{
    /// <summary>
    /// Gets the subsidiaries of the dossier; only the customer 360 summary loads them.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<SbcCustomerDossierDto>? Subsidiaries { get; init; }
}
