// <copyright file="UpdateCustomerQuoteSelectionsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quoting.Portal;

/// <summary>
/// Records the choices of the customer on the optional lines and the alternatives of a proposal (Laravel
/// "UpdateCustomerQuoteSelectionsCommand").
/// </summary>
/// <param name="Token">The token of the link.</param>
/// <param name="Session">The session opened with the PIN, if any.</param>
/// <param name="Selections">Whether each line, by line identifier, is in the offer.</param>
/// <param name="IpAddress">The address the customer came from.</param>
public sealed record UpdateCustomerQuoteSelectionsCommand(string? Token, string? Session, IReadOnlyDictionary<string, bool>? Selections, string? IpAddress) : ICommand<PublicProposalDto>;
