// <copyright file="CapturingStatementMailer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.Concurrent;
using FatturaFacile.Application.AgentCommissions.Statements;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A mail transport for the commission statements that keeps the messages instead of sending them.
/// </summary>
public sealed class CapturingStatementMailer : ICommissionStatementMailer
{
    private readonly ConcurrentQueue<CommissionStatementMail> _sent = new();

    /// <summary>Gets the messages sent so far.</summary>
    public IReadOnlyList<CommissionStatementMail> Sent => [.. _sent];

    /// <inheritdoc/>
    public Task SendAsync(CommissionStatementMail mail, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(mail);
        _sent.Enqueue(mail);
        return Task.CompletedTask;
    }
}
