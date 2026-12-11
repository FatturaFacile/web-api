// <copyright file="GetPublicQuoteProposalQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quoting.Portal;

/// <summary>
/// Opens the proposal behind a public link (Laravel "GetPublicQuoteProposalQuery").
/// </summary>
/// <param name="Token">The token of the link.</param>
/// <param name="Session">The session opened with the PIN, if any.</param>
/// <param name="IpAddress">The address the customer came from.</param>
public sealed record GetPublicQuoteProposalQuery(string? Token, string? Session, string? IpAddress) : IQuery<PublicProposalDto>;
