// <copyright file="ListSelfInvoicesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Esterometro;

/// <summary>
/// Lists the self-invoices, the most recent integration first. The grid filters the columns (document_type, status, sdi_status,
/// passive_invoice_id and the others); the search looks in the number, the supplier and the number of the supplier invoice.
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Search">The text to look for.</param>
/// <param name="IncludeXml">Whether the rows carry the FatturaPA file.</param>
public sealed record ListSelfInvoicesQuery(GridRequest Grid, string? Search, bool IncludeXml) : IQuery<GridResult<SelfInvoiceDto>>;
