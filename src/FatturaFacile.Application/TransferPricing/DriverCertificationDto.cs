// <copyright file="DriverCertificationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>The certified value of an allocation driver.</summary>
/// <param name="Value">The value of the recipient.</param>
/// <param name="CertifiedBy">Who certified it.</param>
/// <param name="CertifiedAt">The certification date.</param>
/// <param name="Period">The period it refers to.</param>
/// <param name="Source">Where it comes from.</param>
public sealed record DriverCertificationDto(decimal? Value, string? CertifiedBy, string? CertifiedAt, string? Period, string? Source);
