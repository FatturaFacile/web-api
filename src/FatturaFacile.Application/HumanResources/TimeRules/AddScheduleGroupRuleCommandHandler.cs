// <copyright file="AddScheduleGroupRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>Handles <see cref="AddScheduleGroupRuleCommand"/>.</summary>
/// <param name="actors">The actors.</param>
/// <param name="groups">The groups.</param>
/// <param name="versions">The versions of the rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class AddScheduleGroupRuleCommandHandler(TimeActors actors, IRepository<ScheduleGroup> groups, IRepository<ScheduleGroupRule> versions, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<AddScheduleGroupRuleCommand, ScheduleGroupRuleDto>
{
    /// <inheritdoc/>
    public Task<ScheduleGroupRuleDto> Handle(AddScheduleGroupRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ScheduleGroupRuleDto> HandleCoreAsync(AddScheduleGroupRuleCommand request, CancellationToken cancellationToken)
    {
        var actor = actors.RequireUserId();
        var groupId = request.GroupId;
        if (!await groups.AnyAsync(x => x.Id == groupId, cancellationToken).ConfigureAwait(false))
        {
            throw TimeRulesErrors.ScheduleGroupNotFound();
        }

        var from = request.ValidFrom.Value!.Value;
        if (await versions.AnyAsync(x => x.ScheduleGroupId == groupId && x.ValidFrom == from, cancellationToken).ConfigureAwait(false))
        {
            throw TimeRulesErrors.ScheduleRuleVersionExists();
        }

        var rule = new ScheduleGroupRule
        {
            ScheduleGroupId = groupId,
            ValidFrom = from,
            ToleranceBeforeMinutes = request.ToleranceBeforeMinutes.Or(fallback: null) ?? 0,
            ToleranceAfterMinutes = request.ToleranceAfterMinutes.Or(fallback: null) ?? 0,
            RoundingMinutes = request.RoundingMinutes.Or(fallback: null) ?? 0,
            RoundingMode = request.RoundingMode.Or(fallback: null) ?? PunchRoundingModes.None,
            NightAllowancePercent = request.NightAllowancePercent.Or(fallback: null),
            SundayAllowancePercent = request.SundayAllowancePercent.Or(fallback: null),
            HolidayAllowancePercent = request.HolidayAllowancePercent.Or(fallback: null),
            DailyAllowanceAmount = request.DailyAllowanceAmount.Or(fallback: null),
            DailyAllowanceMinimumMinutes = request.DailyAllowanceMinimumMinutes.Or(fallback: null) ?? 0,
            CreatedByUserId = actor,
        };
        await versions.AddAsync(rule, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ScheduleGroupRuleDto>(rule);
    }
}
