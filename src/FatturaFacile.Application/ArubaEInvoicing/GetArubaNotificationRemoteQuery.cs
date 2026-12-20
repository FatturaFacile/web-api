// <copyright file="GetArubaNotificationRemoteQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Reads a notification of the SDI from Aruba; the XML it brings is kept on the notification when that has none.</summary>
/// <param name="Id">The notification.</param>
public sealed record GetArubaNotificationRemoteQuery(Guid Id) : IRequest<ArubaNotificationRemoteDto>;
