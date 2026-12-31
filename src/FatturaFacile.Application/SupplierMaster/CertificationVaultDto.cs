// <copyright file="CertificationVaultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The certificate vault of a supplier as the screen reads it.</summary>
/// <param name="Data">The certificates.</param>
/// <param name="Matrix">The validity matrix.</param>
/// <param name="BlockingIssues">The blocking issues.</param>
/// <param name="CountryCode">The country whose certificates apply.</param>
public sealed record CertificationVaultDto(
    IReadOnlyList<SupplierCertificationDto> Data,
    IReadOnlyList<CertificationMatrixRow> Matrix,
    IReadOnlyList<ComplianceIssue> BlockingIssues,
    string CountryCode);
