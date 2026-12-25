// <copyright file="IntercompanyStatementsService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// The consolidated statements of a run in a reporting standard: the standard decides order, layout and labels, the figures are
/// those of the run with its adjustments and the active manual adjustments.
/// </summary>
/// <param name="figures">The run figures.</param>
/// <param name="schedules">The schedules.</param>
/// <param name="cashFlows">The cash flow.</param>
/// <param name="settings">The group settings.</param>
public sealed class IntercompanyStatementsService(
    IntercompanyRunFigures figures,
    IntercompanyRunSchedules schedules,
    IntercompanyCashFlows cashFlows,
    IntercompanySettingsStore settings)
{
    /// <summary>Builds the statements.</summary>
    /// <param name="run">The run.</param>
    /// <param name="group">The group of the run.</param>
    /// <param name="standard">The standard; the default of the group when not given.</param>
    /// <param name="selection">Which statements (see <see cref="IntercompanyStatementSelection"/>); all when not given.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The statements.</returns>
    public Task<IntercompanyStatementsDto> BuildAsync(ConsolidationRun run, ConsolidationGroup group, string? standard, string? selection, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(group);
        return BuildCoreAsync(run, group, standard, selection ?? IntercompanyStatementSelection.All, cancellationToken);
    }

    private static bool Wants(string selection, string statement) =>
        string.Equals(selection, IntercompanyStatementSelection.All, StringComparison.Ordinal) || string.Equals(selection, statement, StringComparison.Ordinal);

    private async Task<IntercompanyStatementsDto> BuildCoreAsync(ConsolidationRun run, ConsolidationGroup group, string? standard, string selection, CancellationToken cancellationToken)
    {
        var code = standard ?? (await settings.ForGroupAsync(group, cancellationToken).ConfigureAwait(false)).DefaultStandard;
        var presentation = IntercompanyStandardProfiles.For(code);
        var accounts = await figures.AccountsAsync(run, cancellationToken).ConfigureAwait(false);
        var schedule = await schedules.NciAsync(run, group, cancellationToken).ConfigureAwait(false);
        var nci = new IntercompanyNciTotalsDto { NetAssets = schedule.TotalNciNetAssets, Profit = schedule.TotalNciProfit };
        var reserve = -accounts.Where(a => string.Equals(a.Code, group.TranslationReserveCode, StringComparison.Ordinal)).Sum(a => a.Net);
        return new IntercompanyStatementsDto
        {
            RunId = run.Id,
            Standard = presentation.Standard,
            Currency = run.GroupCurrency,
            PeriodStart = run.PeriodStart,
            PeriodEnd = run.PeriodEnd,
            TranslationReserve = IntercompanyNumbers.Amount(reserve),
            Nci = nci,
            Presentation = presentation,
            BalanceSheet = Wants(selection, IntercompanyStatementSelection.BalanceSheet)
                ? IntercompanyStatementBuilder.BalanceSheet(accounts, presentation, nci, reserve)
                : null,
            IncomeStatement = Wants(selection, IntercompanyStatementSelection.IncomeStatement)
                ? IntercompanyStatementBuilder.IncomeStatement(accounts, presentation, nci, group.SyntheticCode(ConsolidationVocabulary.RoleMinorityResult), group.SyntheticCode(ConsolidationVocabulary.RoleUnrealisedProfit))
                : null,
            CashFlow = Wants(selection, IntercompanyStatementSelection.CashFlow)
                ? await cashFlows.BuildAsync(run, group, cancellationToken).ConfigureAwait(false)
                : null,
        };
    }
}
