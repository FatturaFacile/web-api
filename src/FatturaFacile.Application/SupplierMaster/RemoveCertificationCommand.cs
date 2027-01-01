// <copyright file="RemoveCertificationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>Removes a certificate.</summary>
/// <param name="Id">The certificate.</param>
public sealed record RemoveCertificationCommand(Guid Id) : IRequest;
