// <copyright file="GetDonorCertificatePdfQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using MediatR;

namespace FatturaFacile.Application.Associations.DonorCertificates;

/// <summary>Prints a donor certificate.</summary>
/// <param name="Id">The certificate.</param>
public sealed record GetDonorCertificatePdfQuery(Guid Id) : IRequest<AssociationFileDto>;
