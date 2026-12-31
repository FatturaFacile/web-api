// <copyright file="GetCustomsCertificateEligibilityQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Customs.OriginCertificates;

/// <summary>Tells what certificate can be issued for an invoice.</summary>
/// <param name="InvoiceId">The invoice.</param>
public sealed record GetCustomsCertificateEligibilityQuery(Guid? InvoiceId) : IQuery<CustomsCertificateEligibilityDto>;
