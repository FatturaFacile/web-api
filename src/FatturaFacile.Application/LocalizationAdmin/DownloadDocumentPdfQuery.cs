// <copyright file="DownloadDocumentPdfQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Portal;
using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Prints a sales document with the print template of the company.</summary>
/// <param name="Type">The document type: invoice, quote or delivery_note.</param>
/// <param name="Id">The document.</param>
public sealed record DownloadDocumentPdfQuery(string Type, Guid Id) : IRequest<PortalPdfFileDto>;
