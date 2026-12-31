// <copyright file="DonorCertificateHolder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.DonorCertificates;

/// <summary>The snapshot of the donor taken when the certificate is issued.</summary>
/// <param name="Name">The name.</param>
/// <param name="TaxCode">The tax code.</param>
/// <param name="Address">The address.</param>
public sealed record DonorCertificateHolder(string Name, string? TaxCode, string? Address);
