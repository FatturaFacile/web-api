// <copyright file="ListCertificationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Talent;

/// <summary>Lists the certifications by expiry date.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListCertificationsQuery(GridRequest Grid) : IRequest<GridResult<CertificationDto>>;
