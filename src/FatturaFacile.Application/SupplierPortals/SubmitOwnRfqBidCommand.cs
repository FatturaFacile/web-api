// <copyright file="SubmitOwnRfqBidCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.Rfqs;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Saves a draft, submits or revises the bid of the signed-in supplier.</summary>
/// <param name="Token">The session token.</param>
/// <param name="RfqId">The request.</param>
/// <param name="Bid">The bid, already validated.</param>
/// <param name="Client">The caller.</param>
public sealed record SubmitOwnRfqBidCommand(string? Token, Guid RfqId, SubmitRfqBidCommand Bid, SupplierPortalClient? Client) : ICommand<OwnRfqQuoteDto>, ITransactionalRequest;
