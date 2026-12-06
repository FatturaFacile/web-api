// <copyright file="PublishRfqCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Publishes a draft RFQ: opens it for bidding and sends every invited supplier a personal portal link (Laravel
/// "PublishAndDispatchRfqCommand").
/// </summary>
/// <param name="Id">The RFQ.</param>
public sealed record PublishRfqCommand(Guid Id) : ICommand<RfqDto>, ITransactionalRequest;
