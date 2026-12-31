// <copyright file="IntercompanyScopeValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// The first step of the guided consolidation: scope and tree validation. Without writing anything it checks that the group has a
/// parent and members, that every holder is in the group, that the ownership percentages are valid, that every foreign entity has the
/// rates a run needs (fixed for the period or published) and that every entity has balances to consolidate.
/// </summary>
/// <param name="periods">The fiscal periods of the group owner.</param>
/// <param name="years">The fiscal years of the group owner.</param>
/// <param name="members">The group members.</param>
/// <param name="periodRates">The rates the group fixed.</param>
/// <param name="ledgers">The member ledger reader.</param>
/// <param name="rates">The exchange rates.</param>
public sealed class IntercompanyScopeValidator(
    IRepository<FiscalPeriod> periods,
    IRepository<FiscalYear> years,
    IRepository<ConsolidationMember> members,
    IRepository<IntercompanyPeriodRate> periodRates,
    IMemberLedgerReader ledgers,
    ConsolidationRates rates)
{
    /// <summary>Validates a group for a fiscal period of its owner.</summary>
    /// <param name="group">The group.</param>
    /// <param name="fiscalPeriodId">The fiscal period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The checks.</returns>
    /// <exception cref="BusinessRuleViolationException">The period is not one of the parent entity.</exception>
    public Task<IntercompanyScopeValidationDto> ValidateAsync(ConsolidationGroup group, Guid? fiscalPeriodId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(group);
        return ValidateCoreAsync(group, fiscalPeriodId, cancellationToken);
    }

    private static IntercompanyScopeCheckDto Check(string code, bool passed, Guid? entity = null, string? detail = null) =>
        new() { Code = code, Passed = passed, EntityTenantId = entity, Detail = detail };

    private async Task<IntercompanyScopeValidationDto> ValidateCoreAsync(ConsolidationGroup group, Guid? fiscalPeriodId, CancellationToken cancellationToken)
    {
        var period = fiscalPeriodId is { } id ? await periods.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var year = period is null ? null : await years.GetByIdAsync(period.FiscalYearId, cancellationToken).ConfigureAwait(false);
        if (period is null || year is null)
        {
            throw IntercompanyErrors.PeriodInvalid();
        }

        var rows = await members.ListAsync(m => m.GroupId == group.Id, cancellationToken).ConfigureAwait(false);
        var fixedRates = await periodRates.ListAsync(r => r.GroupCurrency == group.GroupCurrency && r.PeriodEnd == period.EndDate, cancellationToken).ConfigureAwait(false);
        var ids = rows.Select(m => m.MemberTenantId).ToHashSet();
        var checks = new List<IntercompanyScopeCheckDto>
        {
            Check("has_parent", rows.Any(m => m.IsParent)),
            Check("has_members", rows.Count > 1),
        };

        foreach (var member in rows.OrderByDescending(m => m.IsParent).ThenBy(m => m.MemberTenantId))
        {
            var entity = member.MemberTenantId;
            var percentage = member.OwnershipPercentage;
            checks.Add(Check("ownership_valid", member.IsParent || percentage is > 0m and <= 100m, entity, ConsolidationNumbers.Text(percentage)));
            checks.Add(Check("holder_in_group", member.HolderTenantId is null || ids.Contains(member.HolderTenantId.Value), entity, member.HolderTenantId?.ToString()));

            var (start, end) = ConsolidationLedgerWindow.For(member, year.StartDate, period.EndDate);
            var ledger = await ledgers.ReadAsync(entity, start, end, cancellationToken).ConfigureAwait(false);
            checks.Add(Check("currency_defined", ledger.Currency.Length > 0, entity, ledger.Currency));
            checks.Add(await RateCheckAsync(entity, ledger.Currency, group.GroupCurrency, year.StartDate, period.EndDate, fixedRates, cancellationToken).ConfigureAwait(false));
            checks.Add(Check("trial_balance_ready", ledger.Accounts.Count > 0, entity));
        }

        return new IntercompanyScopeValidationDto { Ready = checks.TrueForAll(c => c.Passed), Checks = checks };
    }

    private async Task<IntercompanyScopeCheckDto> RateCheckAsync(Guid entity, string currency, string groupCurrency, DateOnly yearStart, DateOnly periodEnd, IReadOnlyList<IntercompanyPeriodRate> fixedRates, CancellationToken cancellationToken)
    {
        try
        {
            _ = await rates.TranslationAsync(currency, groupCurrency, yearStart, periodEnd, fixedRates, cancellationToken).ConfigureAwait(false);
            return Check("rate_available", passed: true, entity, currency + "/" + groupCurrency);
        }
        catch (BusinessRuleViolationException exception)
        {
            return Check("rate_available", passed: false, entity, exception.Message);
        }
    }
}
