// <copyright file="GetCertificateFileQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Quality.Certificates;

/// <summary>The PDF of a certificate.</summary>
/// <param name="Id">The certificate.</param>
public sealed record GetCertificateFileQuery(Guid Id) : IRequest<CertificateDownload>;
