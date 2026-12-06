// <copyright file="IStatementMailer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Insights;

/// <summary>
/// Delivers an account statement by e-mail. No mail transport is part of the platform yet, so the default
/// implementation fails with a 503 problem; register a real one to enable "POST
/// /api/v1/crm/contacts/{id}/statement/email".
/// </summary>
public interface IStatementMailer
{
    /// <summary>
    /// Sends a statement.
    /// </summary>
    /// <param name="statement">The statement to send.</param>
    /// <param name="recipient">The recipient e-mail address.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the message was handed to the mail transport.</returns>
    public Task SendAsync(ContactStatementDto statement, string recipient, CancellationToken cancellationToken);
}
