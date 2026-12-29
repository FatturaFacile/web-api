// <copyright file="SkippedDonorDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.DonorCertificates;

/// <summary>A donor that got no certificate.</summary>
/// <param name="DonorId">The donor.</param>
/// <param name="Reason">Either nothing_deductible or tax_code_missing.</param>
public sealed record SkippedDonorDto(Guid DonorId, string Reason);
