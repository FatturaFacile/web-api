// <copyright file="VerifyCertificationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>Records the verification of a certificate.</summary>
/// <param name="Id">The certificate.</param>
/// <param name="Status">verified, rejected or pending.</param>
public sealed record VerifyCertificationCommand(Guid Id, string? Status) : IRequest<SupplierCertificationDto>;
