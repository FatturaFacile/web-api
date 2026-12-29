// <copyright file="ListDonorCertificatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Associations.DonorCertificates;

/// <summary>Lists the issued donor certificates.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Year">The year filter.</param>
/// <param name="DonorId">The donor filter.</param>
public sealed record ListDonorCertificatesQuery(GridRequest Grid, int? Year, Guid? DonorId) : IRequest<GridResult<DonorCertificateDto>>;
