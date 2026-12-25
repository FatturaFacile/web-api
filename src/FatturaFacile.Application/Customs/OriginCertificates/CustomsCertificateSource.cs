// <copyright file="CustomsCertificateSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.CrossBorder;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Customs.OriginCertificates;

/// <summary>An invoice with everything a certificate is made from.</summary>
/// <param name="Invoice">The invoice.</param>
/// <param name="Items">Its lines, by position.</param>
/// <param name="Tenant">The company.</param>
/// <param name="Consignee">The customer.</param>
/// <param name="Evaluation">The origin evaluation.</param>
public sealed record CustomsCertificateSource(
    Invoice Invoice,
    IReadOnlyList<InvoiceItem> Items,
    Tenant Tenant,
    Contact? Consignee,
    CustomsOriginEvaluation Evaluation)
{
    /// <summary>Gets the agreement that applies.</summary>
    public FreeTradeAgreement? Agreement => Evaluation.Agreement;
}
