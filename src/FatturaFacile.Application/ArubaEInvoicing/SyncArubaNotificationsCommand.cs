// <copyright file="SyncArubaNotificationsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Reads the notifications of the SDI about an invoice from Aruba and keeps the new ones.</summary>
/// <param name="Id">The invoice.</param>
/// <param name="Direction">The direction the invoice must have: "in" or "out".</param>
/// <param name="WithXml">Whether the notifications of the answer carry their XML.</param>
public sealed record SyncArubaNotificationsCommand(Guid Id, string Direction, bool WithXml) : ICommand<ArubaTransmissionDto>, ITransactionalRequest;
