// <copyright file="GetArubaNotificationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Reads a notification of the SDI.</summary>
/// <param name="Id">The notification.</param>
/// <param name="WithXml">Whether the notification carries its XML.</param>
public sealed record GetArubaNotificationQuery(Guid Id, bool WithXml) : IRequest<ArubaNotificationDto>;
