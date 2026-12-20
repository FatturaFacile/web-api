// <copyright file="ListArubaTransmissionNotificationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Lists the notifications of the SDI about an invoice, oldest first.</summary>
/// <param name="Id">The invoice.</param>
/// <param name="Direction">The direction the invoice must have: "in" or "out".</param>
/// <param name="WithXml">Whether the notifications carry their XML.</param>
public sealed record ListArubaTransmissionNotificationsQuery(Guid Id, string Direction, bool WithXml) : IRequest<IReadOnlyList<ArubaNotificationDto>>;
