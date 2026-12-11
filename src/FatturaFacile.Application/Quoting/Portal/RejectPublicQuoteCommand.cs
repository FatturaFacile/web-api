// <copyright file="RejectPublicQuoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quoting.Portal;

/// <summary>
/// The customer rejects the proposal with a mandatory reason (Laravel "RejectQuoteCommand").
/// </summary>
/// <param name="Token">The token of the link.</param>
/// <param name="Session">The session opened with the PIN, if any.</param>
/// <param name="Reason">The reason.</param>
/// <param name="IpAddress">The address the customer came from.</param>
public sealed record RejectPublicQuoteCommand(string? Token, string? Session, string? Reason, string? IpAddress) : ICommand<PublicProposalStatusDto>;
