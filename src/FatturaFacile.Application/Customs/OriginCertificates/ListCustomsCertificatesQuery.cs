// <copyright file="ListCustomsCertificatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Customs.OriginCertificates;

/// <summary>Lists the origin certificates, newest first.</summary>
/// <param name="Status">Only with this status.</param>
/// <param name="CertificateType">Only of this type.</param>
/// <param name="InvoiceId">Only of this invoice.</param>
/// <param name="Search">Part of the number or of the consignee.</param>
/// <param name="Grid">The grid request.</param>
public sealed record ListCustomsCertificatesQuery(string? Status, string? CertificateType, Guid? InvoiceId, string? Search, GridRequest Grid)
    : IQuery<GridResult<CustomsCertificateDto>>;
