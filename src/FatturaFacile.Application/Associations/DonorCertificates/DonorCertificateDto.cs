// <copyright file="DonorCertificateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;

namespace FatturaFacile.Application.Associations.DonorCertificates;

/// <summary>A donor certificate.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="DonorId">The donor.</param>
/// <param name="FiscalYear">The year of the donations.</param>
/// <param name="CertificateNumber">The number.</param>
/// <param name="SequentialNumber">The number inside the year.</param>
/// <param name="Jurisdiction">The jurisdiction.</param>
/// <param name="TotalDeductibleAmount">The deductible total.</param>
/// <param name="TotalNonDeductibleAmount">The total that is not deductible.</param>
/// <param name="DonationsCount">The donations covered.</param>
/// <param name="IssuedOn">The day of issue.</param>
/// <param name="Holder">The donor at the time of issue.</param>
/// <param name="CancelledAt">The cancellation instant.</param>
/// <param name="CancellationReason">The cancellation reason.</param>
public sealed record DonorCertificateDto(
    Guid Id,
    Guid DonorId,
    int FiscalYear,
    string CertificateNumber,
    int SequentialNumber,
    string Jurisdiction,
    decimal TotalDeductibleAmount,
    decimal TotalNonDeductibleAmount,
    int DonationsCount,
    DateOnly IssuedOn,
    DonorCertificateHolder Holder,
    DateTime? CancelledAt,
    string? CancellationReason)
{
    /// <summary>Maps a certificate.</summary>
    /// <param name="certificate">The certificate.</param>
    /// <param name="protector">The protector of the holder.</param>
    /// <returns>The result.</returns>
    public static DonorCertificateDto From(AssociationDonorTaxCertificate certificate, ISecretProtector protector)
    {
        ArgumentNullException.ThrowIfNull(certificate);
        ArgumentNullException.ThrowIfNull(protector);
        var holder = JsonSerializer.Deserialize<DonorCertificateHolder>(protector.Unprotect(certificate.HolderProtected))!;
        return new DonorCertificateDto(
            certificate.Id,
            certificate.DonorId,
            certificate.FiscalYear,
            certificate.CertificateNumber,
            certificate.SequentialNumber,
            certificate.Jurisdiction,
            certificate.TotalDeductibleAmount,
            certificate.TotalNonDeductibleAmount,
            certificate.DonationsCount,
            certificate.IssuedOn,
            holder,
            certificate.CancelledAt,
            certificate.CancellationReason);
    }
}
