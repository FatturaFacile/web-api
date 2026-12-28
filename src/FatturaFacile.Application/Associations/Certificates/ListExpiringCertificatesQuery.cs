// <copyright file="ListExpiringCertificatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Associations.Certificates;

/// <summary>Lists the certificates ending within the alert days.</summary>
/// <param name="Days">The days, the company setting when null.</param>
/// <param name="Grid">The grid request.</param>
public sealed record ListExpiringCertificatesQuery(int? Days, GridRequest Grid) : IRequest<GridResult<CertificateDto>>;
