// <copyright file="RunSimulator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TransferPricing;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Checks the scope of a run and computes its allocation.</summary>
/// <param name="agreements">The agreements.</param>
/// <param name="costs">The cost collector.</param>
public sealed class RunSimulator(IRepository<TransferPricingAgreement> agreements, RunCostCollector costs)
{
    /// <summary>Checks an input.</summary>
    /// <param name="input">The validated input.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The run context.</returns>
    public Task<RunContext> ResolveAsync(RunInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return ResolveCoreAsync(input, cancellationToken);
    }

    /// <summary>Computes the allocation.</summary>
    /// <param name="context">The run.</param>
    /// <param name="exceptRunId">A run whose costs do not count as charged.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The allocation.</returns>
    public Task<RunAllocation> ComputeAsync(RunContext context, Guid? exceptRunId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        return ComputeCoreAsync(context, exceptRunId, cancellationToken);
    }

    private static void Ensure(TransferPricingAgreement agreement, DateOnly from, DateOnly to, string currency)
    {
        if (!string.Equals(agreement.Status, TransferPricingVocabulary.Active, StringComparison.Ordinal))
        {
            throw TransferPricingErrors.AgreementNotActive(agreement.ContractCode);
        }

        if (agreement.EffectiveFrom > from || agreement.EffectiveTo < to)
        {
            throw TransferPricingErrors.PeriodNotCovered(agreement.ContractCode);
        }

        if (!string.Equals(agreement.Currency, currency, StringComparison.Ordinal))
        {
            throw TransferPricingErrors.CurrencyMismatch(agreement.ContractCode);
        }
    }

    private async Task<RunContext> ResolveCoreAsync(RunInput input, CancellationToken cancellationToken)
    {
        Guid[] ids = [.. (input.AgreementIds ?? []).OfType<Guid>().Distinct()];
        if (ids.Length == 0)
        {
            throw TransferPricingErrors.AgreementsRequired();
        }

        var found = (await agreements.ListAsync(a => ids.Contains(a.Id), cancellationToken).ConfigureAwait(false))
            .OrderBy(a => a.ContractCode, StringComparer.Ordinal)
            .ToList();
        if (found.Count != ids.Length)
        {
            throw TransferPricingErrors.AgreementNotFound();
        }

        var (from, to) = (input.PeriodStart!.Value, input.PeriodEnd!.Value);
        var currency = input.Currency ?? found[0].Currency;
        foreach (var agreement in found)
        {
            Ensure(agreement, from, to, currency);
        }

        var overrides = new Dictionary<string, RunOverride>(StringComparer.Ordinal);
        foreach (var item in input.Overrides ?? [])
        {
            overrides[item.SourceReferenceId!] = new RunOverride(item.Classification!, item.Note!.Trim());
        }

        return new RunContext(found, from, to, input.ExchangeRate ?? 1m, currency, input.PeriodKind ?? TransferPricingRunVocabulary.Monthly, overrides);
    }

    private async Task<RunAllocation> ComputeCoreAsync(RunContext context, Guid? exceptRunId, CancellationToken cancellationToken)
    {
        var collected = await costs.CollectAsync(context, exceptRunId, cancellationToken).ConfigureAwait(false);
        return RunAllocationEngine.Allocate(collected, context.Agreements, context.ExchangeRate, context.Overrides);
    }
}
