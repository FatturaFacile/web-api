// <copyright file="RequestPublicQuoteChangesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// The customer asks changes instead of signing: the link is closed and the request is recorded on the quote. Public.
/// </summary>
/// <param name="Token">The token of the link.</param>
/// <param name="Message">The requested changes.</param>
/// <param name="IpAddress">The IP address of the customer.</param>
/// <param name="UserAgent">The user agent of the customer.</param>
public sealed record RequestPublicQuoteChangesCommand(string? Token, string? Message, string? IpAddress, string? UserAgent) : ICommand<QuoteSignatureRequestDto>, ITransactionalRequest;
