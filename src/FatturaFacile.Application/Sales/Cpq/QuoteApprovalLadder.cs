// <copyright file="QuoteApprovalLadder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Finds the level of the approval ladder of a quote that a user may decide (Laravel "QuoteApprovalEvaluator::nextPending").
/// </summary>
/// <param name="requests">The approval requests.</param>
public sealed class QuoteApprovalLadder(IRepository<QuoteApprovalRequest> requests)
{
    /// <summary>
    /// Gets the lowest pending level of the quote the role may decide: owners and administrators decide every level, the other
    /// roles only the level of their role.
    /// </summary>
    /// <param name="quoteId">The quote.</param>
    /// <param name="role">The role of the user in the tenant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The level to decide and the levels that stay pending.</returns>
    /// <exception cref="RequestValidationException">No level is pending or the role cannot decide the next one (error on "quote").</exception>
    public Task<QuoteApprovalStep> NextAsync(Guid quoteId, string role, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(role);
        return NextCoreAsync(quoteId, role, cancellationToken);
    }

    private async Task<QuoteApprovalStep> NextCoreAsync(Guid quoteId, string role, CancellationToken cancellationToken)
    {
        var stored = await requests.ListAsync(r => r.QuoteId == quoteId, cancellationToken).ConfigureAwait(false);
        var pending = stored
            .Where(r => string.Equals(r.Status, QuoteApprovalStatuses.Pending, StringComparison.Ordinal))
            .OrderBy(r => r.Level)
            .ToList();
        if (pending.Count == 0)
        {
            throw RequestValidationException.ForField("quote", "There is no approval level waiting for a decision.");
        }

        var decidesEveryLevel = string.Equals(role, TenantRoles.Owner, StringComparison.Ordinal) || string.Equals(role, TenantRoles.Admin, StringComparison.Ordinal);
        if (!decidesEveryLevel && !string.Equals(pending[0].RequiredRole, role, StringComparison.Ordinal))
        {
            throw RequestValidationException.ForField("quote", "Your role cannot decide the next approval level.");
        }

        // The list is read without tracking: the levels are decided on tracked instances, or the decision would not be saved
        List<QuoteApprovalRequest> tracked = [];
        foreach (var row in pending)
        {
            tracked.Add((await requests.GetByIdAsync(row.Id, cancellationToken).ConfigureAwait(false))!);
        }

        return new QuoteApprovalStep(tracked[0], tracked.GetRange(1, tracked.Count - 1));
    }
}
