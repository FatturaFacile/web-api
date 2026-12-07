// <copyright file="UsTaxExemptionCertificateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// A sales tax exemption certificate as the API returns it; the days are "Y-m-d".
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="ContactId">The customer.</param>
/// <param name="JurisdictionId">The jurisdiction the certificate is limited to, or <see langword="null"/>.</param>
/// <param name="State">The state code.</param>
/// <param name="CertificateNumber">The number of the certificate.</param>
/// <param name="Reason">The reason of the exemption.</param>
/// <param name="IssuedOn">The day the certificate was issued.</param>
/// <param name="ExpiresOn">The day it expires, or <see langword="null"/>.</param>
/// <param name="IsActive">Whether the certificate can be used.</param>
/// <param name="Notes">The notes.</param>
public sealed record UsTaxExemptionCertificateDto(
    Guid Id,
    Guid ContactId,
    Guid? JurisdictionId,
    string State,
    string CertificateNumber,
    string Reason,
    string IssuedOn,
    string? ExpiresOn,
    bool IsActive,
    string? Notes)
{
    /// <summary>
    /// Builds the DTO of a certificate.
    /// </summary>
    /// <param name="certificate">The certificate.</param>
    /// <returns>The DTO.</returns>
    public static UsTaxExemptionCertificateDto From(UsTaxExemptionCertificate certificate)
    {
        ArgumentNullException.ThrowIfNull(certificate);
        return new UsTaxExemptionCertificateDto(
            certificate.Id,
            certificate.ContactId,
            certificate.JurisdictionId,
            certificate.State,
            certificate.CertificateNumber,
            certificate.Reason,
            LedgerDateFormat.Day(certificate.IssuedOn),
            certificate.ExpiresOn is { } end ? LedgerDateFormat.Day(end) : null,
            certificate.IsActive,
            certificate.Notes);
    }
}
