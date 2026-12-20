// <copyright file="SyncArubaCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Aligns the company with Aruba: the state and the notifications of the issued invoices, and the received invoices.</summary>
public sealed record SyncArubaCommand : ICommand<ArubaSyncResultDto>, ITransactionalRequest;
