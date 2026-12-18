// <copyright file="OvertimeRuleWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>Applies the values of an overtime rule, checks them against the stored rules and saves.</summary>
/// <param name="rules">The rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class OvertimeRuleWriter(IRepository<OvertimeRule> rules, IUnitOfWork unitOfWork, IMapper mapper)
{
    /// <summary>Stores a new or changed rule.</summary>
    /// <param name="rule">The rule.</param>
    /// <param name="fields">The sent values.</param>
    /// <param name="creating">Whether the rule is new.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored rule.</returns>
    public Task<OvertimeRuleDto> SaveAsync(OvertimeRule rule, OvertimeRuleFields fields, bool creating, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rule);
        ArgumentNullException.ThrowIfNull(fields);
        return SaveCoreAsync(rule, fields, creating, cancellationToken);
    }

    private static void Apply(OvertimeRule rule, OvertimeRuleFields fields)
    {
        rule.Code = fields.Code.Or(fallback: null)?.Trim() ?? rule.Code;
        rule.Name = fields.Name.Or(fallback: null)?.Trim() ?? rule.Name;
        rule.Basis = fields.Basis.Or(fallback: null) ?? rule.Basis;
        rule.ThresholdMinutes = fields.ThresholdMinutes.Or(fallback: null) ?? rule.ThresholdMinutes;
        rule.PremiumPercent = fields.PremiumPercent.Or(fallback: null) ?? rule.PremiumPercent;
        rule.WageTypeCode = fields.WageTypeCode.Or(rule.WageTypeCode);
        rule.Priority = fields.Priority.Or(fallback: null) ?? rule.Priority;
        rule.ValidFrom = fields.ValidFrom.Or(rule.ValidFrom);
        rule.ValidTo = fields.ValidTo.Or(rule.ValidTo);
        rule.IsActive = fields.IsActive.Or(fallback: null) ?? rule.IsActive;
        rule.SourceReference = fields.SourceReference.Or(rule.SourceReference);
        rule.TimeBankEligible = fields.TimeBankEligible.Or(fallback: null) ?? rule.TimeBankEligible;
        rule.TimeBankCreditPercent = fields.TimeBankCreditPercent.Or(fallback: null) ?? rule.TimeBankCreditPercent;
    }

    private async Task<OvertimeRuleDto> SaveCoreAsync(OvertimeRule rule, OvertimeRuleFields fields, bool creating, CancellationToken cancellationToken)
    {
        Apply(rule, fields);
        if (rule.ValidFrom is { } from && rule.ValidTo is { } to && to < from)
        {
            throw TimeRulesErrors.OvertimeRulePeriod();
        }

        var (id, code) = (rule.Id, rule.Code);
        if (await rules.AnyAsync(x => x.Code == code && x.Id != id, cancellationToken).ConfigureAwait(false))
        {
            throw TimeRulesErrors.OvertimeRuleCodeExists();
        }

        if (creating)
        {
            await rules.AddAsync(rule, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            rules.Update(rule);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<OvertimeRuleDto>(rule);
    }
}
