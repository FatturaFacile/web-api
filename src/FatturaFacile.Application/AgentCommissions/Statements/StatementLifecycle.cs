// <copyright file="StatementLifecycle.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// The rules that the transitions of a statement share (Laravel "StatementService::assertStatus" and "assertPayoutNotBlocked"). The
/// lifecycle is draft, approved, invoiced, paid, or void while the statement is draft or approved.
/// </summary>
/// <param name="lines">The statement lines.</param>
/// <param name="entries">The ledger entries.</param>
public sealed class StatementLifecycle(IRepository<StatementLine> lines, IRepository<CommissionEntry> entries)
{
    /// <summary>Refuses an action that the status of the statement does not allow.</summary>
    /// <param name="statement">The statement.</param>
    /// <param name="allowed">The statuses the action accepts.</param>
    /// <param name="code">The code of the refusal.</param>
    /// <exception cref="Domain.Exceptions.ConflictException">The statement is in another status.</exception>
    public static void AssertStatus(Statement statement, IReadOnlyCollection<string> allowed, string code)
    {
        ArgumentNullException.ThrowIfNull(statement);
        ArgumentNullException.ThrowIfNull(allowed);
        if (!allowed.Contains(statement.Status, StringComparer.Ordinal))
        {
            throw StatementErrors.WrongStatus(code);
        }
    }

    /// <summary>
    /// Refuses the approval or the payout of a statement while the collection of one of its invoices is no longer reconciled: the
    /// eligible amount of an entry falls below what the statement settled when a bank reconciliation is undone.
    /// </summary>
    /// <param name="statement">The statement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the check passed.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">The payout is blocked.</exception>
    public Task AssertPayoutNotBlockedAsync(Statement statement, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(statement);
        return CheckPayoutAsync(statement, cancellationToken);
    }

    private async Task CheckPayoutAsync(Statement statement, CancellationToken cancellationToken)
    {
        var rows = await lines.ListAsync(l => l.StatementId == statement.Id, cancellationToken).ConfigureAwait(false);
        var blocked = new List<string>();
        foreach (var line in rows)
        {
            var entry = await entries.GetByIdAsync(line.EntryId, cancellationToken).ConfigureAwait(false);
            var number = line.InvoiceNumber ?? string.Empty;
            if (entry is not null && entry.EligibleAmount < entry.SettledAmount && !blocked.Contains(number, StringComparer.Ordinal))
            {
                blocked.Add(number);
            }
        }

        if (blocked.Count > 0)
        {
            throw StatementErrors.Blocked(string.Join(", ", blocked));
        }
    }
}
