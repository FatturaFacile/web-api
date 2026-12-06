// <copyright file="CancelRfqCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Cancels a request for quotation (Laravel "CancelRfqCommand").
/// </summary>
/// <param name="Id">The RFQ.</param>
/// <param name="Reason">The reason, if any.</param>
public sealed record CancelRfqCommand(Guid Id, string? Reason) : ICommand<RfqDto>, ITransactionalRequest;
