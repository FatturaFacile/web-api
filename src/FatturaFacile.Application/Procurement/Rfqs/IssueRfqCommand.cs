// <copyright file="IssueRfqCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Issues a draft RFQ the legacy way: the buyer records the quotes the suppliers send back (no portal link is dispatched).
/// </summary>
/// <param name="Id">The RFQ.</param>
public sealed record IssueRfqCommand(Guid Id) : ICommand<RfqDto>, ITransactionalRequest;
