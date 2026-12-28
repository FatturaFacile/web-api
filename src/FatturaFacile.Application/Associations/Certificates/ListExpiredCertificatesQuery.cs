// <copyright file="ListExpiredCertificatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Associations.Certificates;

/// <summary>Lists the expired certificates not replaced by a later one.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListExpiredCertificatesQuery(GridRequest Grid) : IRequest<GridResult<CertificateDto>>;
