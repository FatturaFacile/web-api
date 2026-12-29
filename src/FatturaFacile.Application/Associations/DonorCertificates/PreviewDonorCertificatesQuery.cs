// <copyright file="PreviewDonorCertificatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.DonorCertificates;

/// <summary>Previews the certificates of a year.</summary>
/// <param name="Year">The year, the current one when not given.</param>
/// <param name="DonorId">The donor filter.</param>
public sealed record PreviewDonorCertificatesQuery(int? Year, Guid? DonorId) : IRequest<IReadOnlyList<DonorCertificatePreviewDto>>;
