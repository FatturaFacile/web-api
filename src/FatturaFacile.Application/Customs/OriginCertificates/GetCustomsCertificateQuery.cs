// <copyright file="GetCustomsCertificateQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Customs.OriginCertificates;

/// <summary>Shows a certificate with its goods lines.</summary>
/// <param name="Id">The certificate.</param>
public sealed record GetCustomsCertificateQuery(Guid Id) : IQuery<CustomsCertificateDto>;
