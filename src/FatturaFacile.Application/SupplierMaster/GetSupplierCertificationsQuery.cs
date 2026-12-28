// <copyright file="GetSupplierCertificationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>Reads the certificate vault of a supplier.</summary>
/// <param name="SupplierId">The supplier.</param>
public sealed record GetSupplierCertificationsQuery(Guid SupplierId) : IRequest<CertificationVaultDto>;
