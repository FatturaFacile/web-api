// <copyright file="GetArubaTransmissionFileQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Reads a file of an invoice: its XML, its ZIP archive or its proof of preservation.</summary>
/// <param name="Id">The invoice.</param>
/// <param name="Direction">The direction the invoice must have: "in" or "out".</param>
/// <param name="Document">The file: <see cref="Domain.ArubaEInvoicing.ArubaDownloadTypes.Xml"/>, <see cref="Domain.ArubaEInvoicing.ArubaDownloadTypes.Zip"/> or <see cref="Domain.ArubaEInvoicing.ArubaDownloadTypes.Pdd"/>.</param>
public sealed record GetArubaTransmissionFileQuery(Guid Id, string Direction, string Document) : IRequest<ArubaFileDto>;
