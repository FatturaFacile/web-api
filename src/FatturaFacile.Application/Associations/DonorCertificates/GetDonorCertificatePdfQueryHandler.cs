// <copyright file="GetDonorCertificatePdfQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.DonorCertificates;

/// <summary>Handles <see cref="GetDonorCertificatePdfQuery"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="certificates">The certificates.</param>
/// <param name="donations">The donations.</param>
/// <param name="jurisdiction">The settings and the company.</param>
/// <param name="protector">The protector of the holder.</param>
public sealed class GetDonorCertificatePdfQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationDonorTaxCertificate> certificates,
    IRepository<AssociationDonation> donations,
    AssociationJurisdiction jurisdiction,
    ISecretProtector protector)
    : IRequestHandler<GetDonorCertificatePdfQuery, AssociationFileDto>
{
    /// <inheritdoc/>
    public Task<AssociationFileDto> Handle(GetDonorCertificatePdfQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AssociationFileDto> HandleCoreAsync(GetDonorCertificatePdfQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireReadAsync(cancellationToken).ConfigureAwait(false);
        var certificate = await certificates.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Certificate not found.");
        var company = await jurisdiction.CompanyAsync(cancellationToken).ConfigureAwait(false);
        var settings = await jurisdiction.SettingsAsync(cancellationToken).ConfigureAwait(false);
        var dto = DonorCertificateDto.From(certificate, protector);
        var rows = await donations.ListAsync(d => d.CertificateId == certificate.Id, cancellationToken).ConfigureAwait(false);
        var swiss = string.Equals(certificate.Jurisdiction, AssociationJurisdiction.Switzerland, StringComparison.Ordinal);
        List<string> lines =
        [
            company.LegalName,
            string.Create(CultureInfo.InvariantCulture, $"Year: {certificate.FiscalYear}"),
            $"Donor: {dto.Holder.Name}",
            $"Tax code: {dto.Holder.TaxCode}",
            $"Address: {dto.Holder.Address}",
        ];
        if (swiss && !string.IsNullOrEmpty(settings.TaxExemptReference))
        {
            lines.Add($"Tax exemption: {settings.TaxExemptReference}");
        }

        if (certificate.CancelledAt is not null)
        {
            // A cancelled certificate releases its donations: only the reason is left to print.
            lines.Add($"CANCELLED: {certificate.CancellationReason}");
        }

        lines.AddRange(rows.OrderBy(d => d.ReceivedOn).ThenBy(d => d.Id).Select(d => string.Create(
            CultureInfo.InvariantCulture,
            $"{d.ReceivedOn:yyyy-MM-dd} {d.PaymentChannel} {d.Amount:0.00} {(d.IsTaxDeductible ? string.Empty : d.NonDeductibleReason)}")));
        lines.Add(string.Create(CultureInfo.InvariantCulture, $"Total deductible: {certificate.TotalDeductibleAmount:0.00} {company.DefaultCurrency}"));
        lines.Add(string.Create(CultureInfo.InvariantCulture, $"Total not deductible: {certificate.TotalNonDeductibleAmount:0.00} {company.DefaultCurrency}"));
        lines.Add(string.Create(CultureInfo.InvariantCulture, $"Issued on: {certificate.IssuedOn:yyyy-MM-dd}"));
        lines.Add("Signature:");
        var title = swiss ? "Donation certificate" : "Receipt for liberal donations";
        return new AssociationFileDto(SimplePdfWriter.Write($"{title} {certificate.CertificateNumber}", lines), "application/pdf", $"certificate-{certificate.CertificateNumber}.pdf");
    }
}
