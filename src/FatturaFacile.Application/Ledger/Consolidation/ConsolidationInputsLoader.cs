// <copyright file="ConsolidationInputsLoader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Ledger.Statements;
using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Loads everything a consolidation run is made from, as of a fiscal period of the group owner: the members with their figures (each
/// member is read in its own tenant, after a check that the signed-in user can still reach it) and rates, and the inputs of the group.
/// Dividends and transactions of a company that left the group are ignored.
/// </summary>
/// <param name="groups">The group store.</param>
/// <param name="directory">The tenant directory.</param>
/// <param name="ledgers">The member ledger reader.</param>
/// <param name="rates">The exchange rates.</param>
/// <param name="calendar">The fiscal calendar lookups.</param>
/// <param name="accountMappings">The group account mapping repository.</param>
/// <param name="relations">The intercompany relation repository.</param>
/// <param name="relationMappings">The intercompany account mapping repository.</param>
/// <param name="acquisitions">The acquisition repository.</param>
/// <param name="adjustments">The fair value adjustment repository.</param>
/// <param name="impairments">The goodwill impairment repository.</param>
/// <param name="dividends">The intragroup dividend repository.</param>
/// <param name="transactions">The intragroup transaction repository.</param>
/// <param name="periodRates">The rates the groups fixed for period ends.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of the loader: the tables a run is made from.")]
public sealed class ConsolidationInputsLoader(
    ConsolidationGroupStore groups,
    ConsolidationTenantDirectory directory,
    IMemberLedgerReader ledgers,
    ConsolidationRates rates,
    StatementCalendar calendar,
    IRepository<ConsolidationAccountMapping> accountMappings,
    IRepository<IntercompanyRelation> relations,
    IRepository<IntercompanyAccountMapping> relationMappings,
    IRepository<ConsolidationAcquisition> acquisitions,
    IRepository<ConsolidationFairValueAdjustment> adjustments,
    IRepository<ConsolidationGoodwillImpairment> impairments,
    IRepository<IntragroupDividend> dividends,
    IRepository<IntragroupTransaction> transactions,
    IRepository<IntercompanyPeriodRate> periodRates)
{
    /// <summary>
    /// Loads the inputs of a group for a fiscal period.
    /// </summary>
    /// <param name="group">The group.</param>
    /// <param name="fiscalPeriodId">The fiscal period of the group owner.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The inputs.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The fiscal period does not exist.</exception>
    /// <exception cref="Exceptions.RequestValidationException">A member is not accessible any more.</exception>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">An exchange rate is missing.</exception>
    public Task<ConsolidationInputs> LoadAsync(ConsolidationGroup group, Guid fiscalPeriodId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(group);
        return LoadCoreAsync(group, fiscalPeriodId, cancellationToken);
    }

    /// <summary>
    /// Loads the acquisitions of a group up to the end of a period, with the rate of each into the group currency.
    /// </summary>
    /// <param name="group">The group.</param>
    /// <param name="periodEnd">The last day of the period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The acquisitions, the oldest first.</returns>
    public Task<IReadOnlyList<AcquisitionInput>> AcquisitionsAsync(ConsolidationGroup group, DateOnly periodEnd, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(group);
        return AcquisitionsCoreAsync(group, periodEnd, cancellationToken);
    }

    private async Task<ConsolidationInputs> LoadCoreAsync(ConsolidationGroup group, Guid fiscalPeriodId, CancellationToken cancellationToken)
    {
        var period = await calendar.PeriodAsync(fiscalPeriodId, cancellationToken).ConfigureAwait(false);
        var year = await calendar.YearAsync(period.FiscalYearId, cancellationToken).ConfigureAwait(false);
        var memberRows = await groups.MembersAsync(group.Id, cancellationToken).ConfigureAwait(false);
        var fixedRates = await periodRates.ListAsync(r => r.GroupCurrency == group.GroupCurrency && r.PeriodEnd == period.EndDate, cancellationToken).ConfigureAwait(false);
        var members = await MembersAsync(group, memberRows, year.StartDate, period.EndDate, fixedRates, cancellationToken).ConfigureAwait(false);
        var tenants = memberRows.Select(m => m.MemberTenantId).ToHashSet();
        var mappings = await accountMappings.ListAsync(m => m.GroupId == group.Id, cancellationToken).ConfigureAwait(false);
        var dividendRows = await dividends.ListAsync(d => d.GroupId == group.Id && d.DividendDate >= year.StartDate && d.DividendDate <= period.EndDate, cancellationToken).ConfigureAwait(false);
        return new ConsolidationInputs(
            group,
            period.Id,
            year.StartDate,
            period.StartDate,
            period.EndDate,
            members,
            [.. mappings.OrderBy(m => m.GroupAccountCode, StringComparer.Ordinal).ThenBy(m => m.MemberTenantId).ThenBy(m => m.AccountId)],
            await RelationsAsync(group, cancellationToken).ConfigureAwait(false),
            await AcquisitionsCoreAsync(group, period.EndDate, cancellationToken).ConfigureAwait(false),
            [.. dividendRows.Where(d => tenants.Contains(d.PayerTenantId) && tenants.Contains(d.ReceiverTenantId)).OrderBy(d => d.DividendDate).ThenBy(d => d.Id)],
            await TransactionsAsync(group, tenants, period.EndDate, cancellationToken).ConfigureAwait(false));
    }

    private async Task<IReadOnlyList<ConsolidationMemberInput>> MembersAsync(ConsolidationGroup group, IReadOnlyList<ConsolidationMember> memberRows, DateOnly yearStart, DateOnly periodEnd, IReadOnlyList<IntercompanyPeriodRate> fixedRates, CancellationToken cancellationToken)
    {
        var names = await directory.NamesAsync([.. memberRows.Select(m => m.MemberTenantId)], cancellationToken).ConfigureAwait(false);
        var result = new List<ConsolidationMemberInput>(memberRows.Count);
        foreach (var member in memberRows)
        {
            if (!await directory.IsAccessibleAsync(member.MemberTenantId, cancellationToken).ConfigureAwait(false))
            {
                throw ConsolidationErrors.Invalid("group_id", ConsolidationErrors.MemberInaccessibleMessage);
            }

            var (windowStart, windowEnd) = ConsolidationLedgerWindow.For(member, yearStart, periodEnd);
            var ledger = await ledgers.ReadAsync(member.MemberTenantId, windowStart, windowEnd, cancellationToken).ConfigureAwait(false);
            var translation = await rates.TranslationAsync(ledger.Currency, group.GroupCurrency, yearStart, periodEnd, fixedRates, cancellationToken).ConfigureAwait(false);
            var name = names.TryGetValue(member.MemberTenantId, out var found) ? found : member.MemberTenantId.ToString();
            result.Add(new ConsolidationMemberInput(member, name, ledger, translation.Closing, translation.Average, translation.Historical));
        }

        return result;
    }

    private async Task<IReadOnlyList<RelationInput>> RelationsAsync(ConsolidationGroup group, CancellationToken cancellationToken)
    {
        var rows = (await relations.ListAsync(r => r.GroupId == group.Id, cancellationToken).ConfigureAwait(false)).OrderBy(r => r.CreatedAt).ThenBy(r => r.Id).ToList();
        var ids = rows.ConvertAll(r => r.Id);
        var mappings = await relationMappings.ListAsync(m => ids.Contains(m.RelationId), cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(r => new RelationInput(r, [.. mappings.Where(m => m.RelationId == r.Id).OrderBy(m => m.MappingType, StringComparer.Ordinal).ThenBy(m => m.AccountAId)]))];
    }

    private async Task<IReadOnlyList<AcquisitionInput>> AcquisitionsCoreAsync(ConsolidationGroup group, DateOnly periodEnd, CancellationToken cancellationToken)
    {
        var rows = (await acquisitions.ListAsync(a => a.GroupId == group.Id && a.AcquisitionDate <= periodEnd, cancellationToken).ConfigureAwait(false))
            .OrderBy(a => a.AcquisitionDate)
            .ThenBy(a => a.Id)
            .ToList();
        var ids = rows.ConvertAll(a => a.Id);
        var allAdjustments = await adjustments.ListAsync(a => ids.Contains(a.AcquisitionId), cancellationToken).ConfigureAwait(false);
        var allImpairments = await impairments.ListAsync(i => ids.Contains(i.AcquisitionId), cancellationToken).ConfigureAwait(false);
        var result = new List<AcquisitionInput>(rows.Count);
        foreach (var acquisition in rows)
        {
            var rate = await AcquisitionRateAsync(group, acquisition, periodEnd, cancellationToken).ConfigureAwait(false);
            result.Add(new AcquisitionInput(
                acquisition,
                [.. allAdjustments.Where(a => a.AcquisitionId == acquisition.Id).OrderBy(a => a.AccountCode, StringComparer.Ordinal).ThenBy(a => a.Id)],
                [.. allImpairments.Where(i => i.AcquisitionId == acquisition.Id).OrderBy(i => i.FiscalYear)],
                rate));
        }

        return result;
    }

    private async Task<decimal> AcquisitionRateAsync(ConsolidationGroup group, ConsolidationAcquisition acquisition, DateOnly periodEnd, CancellationToken cancellationToken)
    {
        if (acquisition.InputCurrency is not { } currency)
        {
            return 1m;
        }

        var date = string.Equals(group.GoodwillTranslation, ConsolidationVocabulary.Closing, StringComparison.Ordinal) ? periodEnd : acquisition.AcquisitionDate;
        return await rates.RateAsync(currency, group.GroupCurrency, date, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IReadOnlyList<TransactionInput>> TransactionsAsync(ConsolidationGroup group, HashSet<Guid> tenants, DateOnly periodEnd, CancellationToken cancellationToken)
    {
        var rows = (await transactions.ListAsync(t => t.GroupId == group.Id && t.TransactionDate <= periodEnd, cancellationToken).ConfigureAwait(false))
            .Where(t => tenants.Contains(t.SellerTenantId) && tenants.Contains(t.BuyerTenantId))
            .OrderBy(t => t.TransactionDate)
            .ThenBy(t => t.Id)
            .ToList();
        var result = new List<TransactionInput>(rows.Count);
        foreach (var transaction in rows)
        {
            var rate = await rates.RateAsync(transaction.Currency, group.GroupCurrency, transaction.TransactionDate, cancellationToken).ConfigureAwait(false);
            result.Add(new TransactionInput(transaction, rate));
        }

        return result;
    }
}
