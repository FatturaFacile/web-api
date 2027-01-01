// <copyright file="AddCertificationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>Adds a certificate.</summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Input">The certificate.</param>
public sealed record AddCertificationCommand(Guid SupplierId, CertificationInput Input) : IRequest<SupplierCertificationDto>;
