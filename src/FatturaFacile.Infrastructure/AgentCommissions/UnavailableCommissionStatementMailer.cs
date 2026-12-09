// <copyright file="UnavailableCommissionStatementMailer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AgentCommissions.Statements;
using FatturaFacile.Application.Exceptions;

namespace FatturaFacile.Infrastructure.AgentCommissions;

/// <summary>
/// Interim <see cref="ICommissionStatementMailer"/>: the platform has no mail transport yet, so sending a commission statement
/// fails with a 503 problem. Replace it (the registration uses "TryAdd") when a mail transport is available.
/// </summary>
public sealed class UnavailableCommissionStatementMailer : ICommissionStatementMailer
{
    /// <summary>
    /// The code of the problem raised when no mail transport is configured.
    /// </summary>
    public const string UnavailableCode = "agent_commissions_statement_mail_unavailable";

    /// <inheritdoc/>
    public Task SendAsync(CommissionStatementMail mail, CancellationToken cancellationToken) =>
        Task.FromException(new ServiceUnavailableException(UnavailableCode, "No mail transport is configured to send commission statements."));
}
