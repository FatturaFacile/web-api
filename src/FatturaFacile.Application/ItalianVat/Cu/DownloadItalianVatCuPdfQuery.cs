// <copyright file="DownloadItalianVatCuPdfQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.Cu;

/// <summary>
/// Downloads the PDF of a certification.
/// </summary>
/// <param name="Id">The certification.</param>
public sealed record DownloadItalianVatCuPdfQuery(Guid Id) : IQuery<ItalianVatExportFile>;
