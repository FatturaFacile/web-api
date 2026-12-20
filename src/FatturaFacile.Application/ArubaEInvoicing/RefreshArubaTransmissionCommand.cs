// <copyright file="RefreshArubaTransmissionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Reads the state of an invoice at Aruba.</summary>
/// <param name="Id">The invoice.</param>
/// <param name="Direction">The direction the invoice must have: "in" or "out".</param>
/// <param name="WithXml">Whether the notifications of the answer carry their XML.</param>
public sealed record RefreshArubaTransmissionCommand(Guid Id, string Direction, bool WithXml) : ICommand<ArubaTransmissionDto>, ITransactionalRequest;
