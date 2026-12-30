// <copyright file="DossierProcessor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.StatutoryFinancials;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Computes everything that depends on the ledger of a dossier.</summary>
/// <param name="builder">The statements.</param>
/// <param name="cashFlows">The cash flow.</param>
/// <param name="workforce">The employees.</param>
/// <param name="clock">The clock.</param>
public sealed class DossierProcessor(StatementBuilder builder, CashFlowBuilder cashFlows, WorkforceRegister workforce, IDateTimeProvider clock)
{
    /// <summary>Recomputes the profit allocation and the hidden reserves.</summary>
    /// <param name="dossier">The dossier.</param>
    /// <param name="bundle">The statements.</param>
    public static void Refresh(StatutoryDossier dossier, StatementBundle bundle)
    {
        ArgumentNullException.ThrowIfNull(dossier);
        ArgumentNullException.ThrowIfNull(bundle);
        dossier.ProfitAllocationJson = StatutoryJson.Write(ProfitAllocationCalculator.Propose(dossier, bundle));
        var swiss = string.Equals(StatutoryStandards.For(bundle.Standard).Jurisdiction, "CH", StringComparison.Ordinal);
        var config = swiss ? StatutoryJson.Read<HiddenReservesConfig>(dossier.HiddenReservesJson) : null;
        dossier.HiddenReservesResultJson = config is null
            ? null
            : HiddenReservesCalculator.Evaluate(
                bundle.Standard,
                config,
                bundle.Quadrature.BalanceSheetTotals.Of("ch.bs.equity"),
                bundle.Quadrature.BalanceSheetTotals.Of(bundle.Codes.BsProfit)).ToJsonString();
    }

    /// <summary>Gets the size figures of the statements.</summary>
    /// <param name="bundle">The statements.</param>
    /// <param name="year">The fiscal year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The figures.</returns>
    public Task<EntityMetricsDto> MetricsAsync(StatementBundle bundle, FiscalYear year, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(bundle);
        ArgumentNullException.ThrowIfNull(year);
        return MetricsCoreAsync(bundle, year, cancellationToken);
    }

    /// <summary>Generates the statements of a dossier.</summary>
    /// <param name="dossier">The dossier.</param>
    /// <param name="request">What to build from.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task GenerateAsync(StatutoryDossier dossier, StatementRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dossier);
        ArgumentNullException.ThrowIfNull(request);
        return GenerateCoreAsync(dossier, request, cancellationToken);
    }

    /// <summary>Builds the cash flow statement from generated statements.</summary>
    /// <param name="dossier">The dossier.</param>
    /// <param name="bundle">The statements.</param>
    /// <param name="year">The fiscal year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task CashFlowAsync(StatutoryDossier dossier, StatementBundle bundle, FiscalYear year, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dossier);
        return CashFlowCoreAsync(dossier, bundle, year, cancellationToken);
    }

    private async Task<EntityMetricsDto> MetricsCoreAsync(StatementBundle bundle, FiscalYear year, CancellationToken cancellationToken)
    {
        var swiss = string.Equals(StatutoryStandards.For(bundle.Standard).Jurisdiction, "CH", StringComparison.Ordinal);
        var revenueLine = swiss
            ? bundle.Codes.IsProfit[..^"profit".Length] + "rev"
            : "it.is.a.1";
        var people = await workforce.AverageAsync(year.StartDate, year.EndDate, cancellationToken).ConfigureAwait(false);
        return new EntityMetricsDto(
            SfMoney.Text(bundle.Quadrature.BalanceSheetTotals.Of(bundle.Codes.BsAssets)),
            SfMoney.Text(bundle.Quadrature.IncomeStatementTotals.Of(revenueLine)),
            SfMoney.Text(swiss ? people.Fte : people.Headcount));
    }

    private async Task GenerateCoreAsync(StatutoryDossier dossier, StatementRequest request, CancellationToken cancellationToken)
    {
        var bundle = await builder.BuildAsync(request, cancellationToken).ConfigureAwait(false);
        StatementStore.Write(dossier, bundle);
        dossier.IncomeStatementMethod = bundle.Method;
        var metrics = await MetricsAsync(bundle, request.Year, cancellationToken).ConfigureAwait(false);
        var strategy = StatutoryStandards.For(dossier.AccountingStandard);
        dossier.EligibilityJson = StatutoryJson.Write(strategy.EvaluateEligibility(metrics, dossier.AccountingStandard));
        if (strategy.CashFlowRequired(dossier.AccountingStandard, metrics) || dossier.CashFlowJson is not null)
        {
            await CashFlowAsync(dossier, bundle, request.Year, cancellationToken).ConfigureAwait(false);
        }

        Refresh(dossier, bundle);
        dossier.Status = StatutoryVocabulary.Reclassified;
        dossier.GeneratedAt = clock.UtcNow;
        dossier.ValidatedAt = null;
        dossier.ValidationStatus = StatutoryVocabulary.ValidationNotRun;
        dossier.XbrlArtifactId = null;
    }

    private async Task CashFlowCoreAsync(StatutoryDossier dossier, StatementBundle bundle, FiscalYear year, CancellationToken cancellationToken)
    {
        var statement = await cashFlows.BuildAsync(bundle, year, dossier.CashFlowMethod, cancellationToken).ConfigureAwait(false);
        dossier.CashFlowJson = StatutoryJson.Write(statement);
    }
}
