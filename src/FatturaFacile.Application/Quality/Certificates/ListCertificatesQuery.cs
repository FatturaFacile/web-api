// <copyright file="ListCertificatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Quality.Certificates;

/// <summary>The certificates of an inspection.</summary>
/// <param name="InspectionId">The inspection.</param>
public sealed record ListCertificatesQuery(Guid InspectionId) : IRequest<IReadOnlyList<CertificateDto>>;
