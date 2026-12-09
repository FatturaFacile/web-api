// <copyright file="ICommissionStatementMailer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// Delivers a commission statement to the agent by e-mail. The platform has no mail transport yet, so the default implementation
/// fails with a 503 problem; register a real one (the registration uses "TryAdd") to enable "POST
/// /api/v1/agent-commissions/statements/{id}/send".
/// </summary>
public interface ICommissionStatementMailer
{
    /// <summary>Sends a message.</summary>
    /// <param name="mail">The message.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the message was handed to the mail transport.</returns>
    public Task SendAsync(CommissionStatementMail mail, CancellationToken cancellationToken);
}
