// <copyright file="ExportDiscountListQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.BillsPortfolio.Attachments;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>The printable list (PDF) or its CSV for the home banking upload.</summary>
/// <param name="Id">The list.</param>
/// <param name="Pdf">True for the PDF, false for the CSV.</param>
/// <param name="Language">The language of the PDF: it (default), de, fr or en.</param>
public sealed record ExportDiscountListQuery(Guid Id, bool Pdf, string? Language) : IQuery<ScanFile>;
