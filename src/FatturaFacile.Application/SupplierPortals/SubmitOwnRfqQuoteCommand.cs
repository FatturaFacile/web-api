// <copyright file="SubmitOwnRfqQuoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Sends a simple quote, once.</summary>
/// <param name="Token">The session token.</param>
/// <param name="RfqId">The request.</param>
/// <param name="Input">The quote.</param>
/// <param name="Client">The caller.</param>
public sealed record SubmitOwnRfqQuoteCommand(string? Token, Guid RfqId, PortalQuoteInput Input, SupplierPortalClient? Client) : ICommand<OwnRfqQuoteDto>, ITransactionalRequest;
