// <copyright file="PostPublicQuoteCommentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quoting.Portal;

/// <summary>
/// The customer asks the sales rep a question on the proposal or on one of its lines (Laravel "PostQuoteCommentCommand").
/// </summary>
/// <param name="Token">The token of the link.</param>
/// <param name="Session">The session opened with the PIN, if any.</param>
/// <param name="Body">The question.</param>
/// <param name="LineId">The line the question is about, if any.</param>
/// <param name="AuthorName">The name of the customer, if given.</param>
/// <param name="IpAddress">The address the customer came from.</param>
public sealed record PostPublicQuoteCommentCommand(string? Token, string? Session, string? Body, Guid? LineId, string? AuthorName, string? IpAddress) : ICommand<PublicCommentCreatedDto>;
