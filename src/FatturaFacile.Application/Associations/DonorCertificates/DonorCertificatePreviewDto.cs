// <copyright file="DonorCertificatePreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.DonorCertificates;

/// <summary>What a donor would get for the year.</summary>
/// <param name="DonorId">The donor.</param>
/// <param name="DonorName">The name.</param>
/// <param name="TaxCode">The tax code.</param>
/// <param name="DonationsCount">The donations still to be certified.</param>
/// <param name="TotalDeductibleAmount">The deductible total.</param>
/// <param name="TotalNonDeductibleAmount">The total that is not deductible.</param>
/// <param name="CanIssue">A value indicating whether something deductible is left.</param>
/// <param name="MissingTaxCode">A value indicating whether the tax code Italy requires is missing.</param>
/// <param name="NonDeductibleReasons">The reasons that keep donations out.</param>
public sealed record DonorCertificatePreviewDto(
    Guid DonorId,
    string DonorName,
    string? TaxCode,
    int DonationsCount,
    decimal TotalDeductibleAmount,
    decimal TotalNonDeductibleAmount,
    bool CanIssue,
    bool MissingTaxCode,
    IReadOnlyList<string> NonDeductibleReasons);
