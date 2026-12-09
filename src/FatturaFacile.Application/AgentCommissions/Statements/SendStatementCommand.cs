// <copyright file="SendStatementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// E-mails the PDF of a statement to the agent.
/// </summary>
public sealed record SendStatementCommand : ICommand<StatementDto>
{
    /// <summary>Longest recipient address.</summary>
    public const int RecipientMaxLength = 190;

    /// <summary>The languages of the document.</summary>
    public static readonly IReadOnlyList<string> Locales = ["it", "en", "de", "fr"];

    /// <summary>Gets the statement.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the address to send to; the e-mail address of the agent when it is missing.</summary>
    public Optional<string?> Recipient { get; init; }

    /// <summary>Gets the language of the document: "it", "en", "de" or "fr"; the language of the request when it is missing.</summary>
    public Optional<string?> Locale { get; init; }
}
