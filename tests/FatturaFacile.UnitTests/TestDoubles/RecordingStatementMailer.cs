// <copyright file="RecordingStatementMailer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AgentCommissions.Statements;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// A mail transport that keeps the messages it was given, or fails on demand.
/// </summary>
public sealed class RecordingStatementMailer : ICommissionStatementMailer
{
    public IList<CommissionStatementMail> Sent { get; } = [];

    public Exception? Failure { get; set; }

    public Task SendAsync(CommissionStatementMail mail, CancellationToken cancellationToken)
    {
        if (Failure is not null)
        {
            return Task.FromException(Failure);
        }

        Sent.Add(mail);
        return Task.CompletedTask;
    }
}
