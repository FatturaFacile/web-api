// <copyright file="GetCustomsCertificateDocumentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Customs.OriginCertificates;

/// <summary>Prints a certificate as a bilingual PDF.</summary>
/// <param name="Id">The certificate.</param>
/// <param name="Language">it_en (default), it_de or it_fr.</param>
public sealed record GetCustomsCertificateDocumentQuery(Guid Id, string? Language) : IQuery<CustomsFile>;
