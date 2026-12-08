// <copyright file="DownloadItalianVatPrintPdfQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.Prints;

/// <summary>
/// Downloads the PDF of a definitive print ("GET /api/v1/italian-vat/register-prints/{id}/pdf").
/// </summary>
/// <param name="Id">The print.</param>
public sealed record DownloadItalianVatPrintPdfQuery(Guid Id) : IQuery<ItalianVatPrintFile>;
