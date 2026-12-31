// <copyright file="RunApproval.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TransferPricing;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Checks that a run can be approved and claims it for the caller.</summary>
/// <param name="repositories">The records.</param>
/// <param name="costs">The cost collector.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RunApproval(
    RunInvoicingRepositories repositories,
    RunCostCollector costs,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    /// <summary>Marks a simulated run as invoiced; a concurrent approval then fails on the version.</summary>
    /// <param name="run">The tracked run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the claim is saved.</returns>
    /// <exception cref="BusinessRuleViolationException">The run cannot be approved.</exception>
    public Task ClaimAsync(TransferPricingRun run, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        return ClaimCoreAsync(run, cancellationToken);
    }

    private async Task ClaimCoreAsync(TransferPricingRun run, CancellationToken cancellationToken)
    {
        // Only a simulated run is approved, so a retry never raises the invoices twice.
        if (!string.Equals(run.Status, TransferPricingRunVocabulary.Simulated, StringComparison.Ordinal))
        {
            throw TransferPricingErrors.RunNotSimulated();
        }

        if (run.TotalRechargeAmount == 0m)
        {
            throw TransferPricingErrors.RunEmpty();
        }

        await EnsureApprovableAsync(run, cancellationToken).ConfigureAwait(false);
        run.Status = TransferPricingRunVocabulary.Invoiced;
        run.ApprovedBy = currentUser.UserId;
        run.ApprovedAt = clock.UtcNow;
        run.Version++;
        repositories.Runs.Update(run);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task EnsureApprovableAsync(TransferPricingRun run, CancellationToken cancellationToken)
    {
        var runId = run.Id;
        Guid[] ids = [.. run.AgreementIds ?? []];
        var agreements = await repositories.Agreements.ListAsync(a => ids.Contains(a.Id), cancellationToken).ConfigureAwait(false);
        if (agreements.FirstOrDefault(a => !a.BenefitTestVerified) is { } unverified)
        {
            throw TransferPricingErrors.BenefitTestNotVerified(unverified.ContractCode);
        }

        if (string.Equals(run.RunType, TransferPricingRunVocabulary.Regular, StringComparison.Ordinal))
        {
            // Another run of the same period may have been approved after this one was simulated.
            var charged = await costs.ChargedSourcesAsync(ids, runId, cancellationToken).ConfigureAwait(false);
            var own = await repositories.Lines.ListAsync(l => l.RunId == runId, cancellationToken).ConfigureAwait(false);
            if (own.Any(l => l.SourceReferenceId is { } source && charged.Contains(source)))
            {
                throw TransferPricingErrors.CostAlreadyCharged();
            }
        }
    }
}
