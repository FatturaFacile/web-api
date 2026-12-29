// <copyright file="GeneratedDonorCertificatesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.DonorCertificates;

/// <summary>The outcome of issuing the certificates of a year.</summary>
/// <param name="Issued">The certificates issued.</param>
/// <param name="Skipped">The donors without a certificate.</param>
public sealed record GeneratedDonorCertificatesDto(IReadOnlyList<DonorCertificateDto> Issued, IReadOnlyList<SkippedDonorDto> Skipped);
