// <copyright file="PreviewArubaTransmissionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Renders the file of an invoice as a read-only HTML page.</summary>
/// <param name="Id">The invoice.</param>
/// <param name="Direction">The direction the invoice must have: "in" or "out".</param>
public sealed record PreviewArubaTransmissionQuery(Guid Id, string Direction) : IRequest<string>;
