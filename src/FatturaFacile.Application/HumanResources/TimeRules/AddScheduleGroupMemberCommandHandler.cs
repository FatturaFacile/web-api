// <copyright file="AddScheduleGroupMemberCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>Handles <see cref="AddScheduleGroupMemberCommand"/>.</summary>
/// <param name="actors">The actors.</param>
/// <param name="groups">The groups.</param>
/// <param name="members">The memberships.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class AddScheduleGroupMemberCommandHandler(TimeActors actors, IRepository<ScheduleGroup> groups, IRepository<ScheduleGroupMember> members, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<AddScheduleGroupMemberCommand, ScheduleGroupMemberDto>
{
    /// <inheritdoc/>
    public Task<ScheduleGroupMemberDto> Handle(AddScheduleGroupMemberCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ScheduleGroupMemberDto> HandleCoreAsync(AddScheduleGroupMemberCommand request, CancellationToken cancellationToken)
    {
        var groupId = request.GroupId;
        if (!await groups.AnyAsync(x => x.Id == groupId, cancellationToken).ConfigureAwait(false))
        {
            throw TimeRulesErrors.ScheduleGroupNotFound();
        }

        var userId = request.EmployeeId.Value!.Value;
        await actors.EnsureMemberAsync(userId, cancellationToken).ConfigureAwait(false);
        var member = new ScheduleGroupMember
        {
            ScheduleGroupId = groupId,
            UserId = userId,
            ValidFrom = request.ValidFrom.Value!.Value,
            ValidTo = request.ValidTo.Or(fallback: null),
        };
        await members.AddAsync(member, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ScheduleGroupMemberDto>(member);
    }
}
