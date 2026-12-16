// <copyright file="PromiseResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.CreditManagement.Collection;
using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CreditManagement.Promises;

/// <summary>
/// Closes a pending promise to pay as kept, broken or cancelled (Laravel "PromiseToPayService::resolve"). A promise is kept when
/// the customer paid at least the promised amount; either way the case re-reads its receivables and goes back to dunning, or is
/// resolved when nothing is left.
/// </summary>
/// <param name="promises">The promises to pay.</param>
/// <param name="cases">The cases.</param>
/// <param name="engine">The case engine.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PromiseResolver(IRepository<CreditPromiseToPay> promises, IRepository<CreditCollectionCase> cases, CollectionCaseEngine engine, IUnitOfWork unitOfWork)
{
    /// <summary>Closes a promise.</summary>
    /// <param name="promise">The promise.</param>
    /// <param name="outcome">The new status: kept, broken or cancelled.</param>
    /// <param name="paidAmount">The amount the customer paid.</param>
    /// <param name="resolvedOn">The day the promise is closed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The closed promise.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The promise is already closed, or a kept promise has no valid payment.</exception>
    public Task<CreditPromiseToPay> ResolveAsync(CreditPromiseToPay promise, string outcome, decimal? paidAmount, DateOnly resolvedOn, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(promise);
        return ResolveCoreAsync(promise, outcome, paidAmount, resolvedOn, cancellationToken);
    }

    private async Task<CreditPromiseToPay> ResolveCoreAsync(CreditPromiseToPay promise, string outcome, decimal? paidAmount, DateOnly resolvedOn, CancellationToken cancellationToken)
    {
        if (!string.Equals(promise.Status, CreditPromiseStatuses.Pending, StringComparison.Ordinal))
        {
            throw CreditManagementErrors.PromiseNotPending();
        }

        decimal? paid = paidAmount is { } given ? ReceivablesMath.Round(given) : null;
        if (string.Equals(outcome, CreditPromiseStatuses.Kept, StringComparison.Ordinal))
        {
            if (paid is null)
            {
                throw CreditManagementErrors.PromisePaidRequired();
            }

            if (paid < promise.PromisedAmount)
            {
                throw CreditManagementErrors.PromisePaidBelow(promise.PromisedAmount.ToString("0.00", CultureInfo.InvariantCulture));
            }
        }

        promise.Status = outcome;
        promise.PaidAmount = paid;
        promise.ResolvedOn = resolvedOn;
        promises.Update(promise);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (await cases.GetByIdAsync(promise.CaseId, cancellationToken).ConfigureAwait(false) is { } owner)
        {
            _ = await engine.RefreshAsync(owner, cancellationToken).ConfigureAwait(false);
        }

        return promise;
    }
}
