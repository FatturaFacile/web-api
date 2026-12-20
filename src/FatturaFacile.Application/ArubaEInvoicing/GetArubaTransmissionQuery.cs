// <copyright file="GetArubaTransmissionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Reads an invoice sent or received through Aruba, with its notifications and answers.</summary>
/// <param name="Id">The invoice.</param>
/// <param name="Direction">The direction the invoice must have: "in" or "out".</param>
/// <param name="WithXml">Whether the notifications carry their XML.</param>
public sealed record GetArubaTransmissionQuery(Guid Id, string Direction, bool WithXml) : IRequest<ArubaTransmissionDto>;
