// <copyright file="UpdateCertificationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>Updates a certificate.</summary>
/// <param name="Id">The certificate.</param>
/// <param name="Input">The changes.</param>
public sealed record UpdateCertificationCommand(Guid Id, CertificationInput Input) : IRequest<SupplierCertificationDto>;
