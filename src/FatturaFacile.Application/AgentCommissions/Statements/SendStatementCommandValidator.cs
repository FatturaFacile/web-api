// <copyright file="SendStatementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm;

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// Validates <see cref="SendStatementCommand"/> (the rules of the Laravel "SendStatementRequest"): the recipient is an e-mail address
/// of at most 190 characters and the language is one of "it", "en", "de" and "fr".
/// </summary>
public sealed class SendStatementCommandValidator : OptionalFieldValidator<SendStatementCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SendStatementCommandValidator"/> class.
    /// </summary>
    public SendStatementCommandValidator()
    {
        Email(c => c.Recipient, "recipient", SendStatementCommand.RecipientMaxLength);
        Choice(c => c.Locale, "locale", SendStatementCommand.Locales);
    }
}
