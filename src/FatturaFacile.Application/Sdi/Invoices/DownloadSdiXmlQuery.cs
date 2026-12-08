// <copyright file="DownloadSdiXmlQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Sdi.Invoices;

/// <summary>
/// The stored file of an invoice, for the manual channel and for archiving.
/// </summary>
/// <param name="InvoiceId">The invoice.</param>
public sealed record DownloadSdiXmlQuery(Guid InvoiceId) : IRequest<SdiXmlFile>;
