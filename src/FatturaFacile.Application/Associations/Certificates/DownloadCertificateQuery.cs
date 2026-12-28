// <copyright file="DownloadCertificateQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using MediatR;

namespace FatturaFacile.Application.Associations.Certificates;

/// <summary>Downloads the scan of a certificate.</summary>
/// <param name="Id">The certificate.</param>
public sealed record DownloadCertificateQuery(Guid Id) : IRequest<AssociationFileDto>;
