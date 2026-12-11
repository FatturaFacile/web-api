// <copyright file="VerifyPublicQuoteAccessCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quoting.Portal;

/// <summary>
/// Exchanges the PIN of a proposal for a short-lived session (Laravel "VerifyPublicQuoteAccessCommand").
/// </summary>
/// <param name="Token">The token of the link.</param>
/// <param name="Pin">The PIN.</param>
/// <param name="IpAddress">The address the customer came from.</param>
public sealed record VerifyPublicQuoteAccessCommand(string? Token, string? Pin, string? IpAddress) : ICommand<PublicProposalSessionDto>;
