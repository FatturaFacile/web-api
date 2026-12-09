// <copyright file="SalesInvoiceSdiXmlDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sdi.Invoices;

/// <summary>
/// The file generated from the sales route.
/// </summary>
/// <param name="InvoiceId">The invoice.</param>
/// <param name="FileName">The file name.</param>
/// <param name="SdiStatus">The SDI status.</param>
/// <param name="XmlPreview">The file.</param>
public sealed record SalesInvoiceSdiXmlDto(Guid InvoiceId, string FileName, string SdiStatus, string XmlPreview);
