// <copyright file="UpdateMemberHouseholdCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;
using MediatR;

namespace FatturaFacile.Application.Associations.NonProfit;

/// <summary>Handles <see cref="UpdateMemberHouseholdCommand"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="members">The people.</param>
/// <param name="families">The households.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateMemberHouseholdCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMember> members,
    IRepository<AssociationFamily> families,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<UpdateMemberHouseholdCommand, MemberHouseholdDto>
{
    /// <inheritdoc/>
    public Task<MemberHouseholdDto> Handle(UpdateMemberHouseholdCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MemberHouseholdDto> HandleCoreAsync(UpdateMemberHouseholdCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var member = await members.GetByIdAsync(request.MemberId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Member not found.");
        if (request.FamilyId.HasValue && request.FamilyId.Value is { } familyId
            && !await families.AnyAsync(f => f.Id == familyId, cancellationToken).ConfigureAwait(false))
        {
            throw new ValidationException([new ValidationFailure("family_id", "The selected value does not exist.")]);
        }

        member.FamilyId = request.FamilyId.Or(member.FamilyId);
        member.IsHouseholdHead = request.IsHouseholdHead.Or(member.IsHouseholdHead) ?? member.IsHouseholdHead;
        member.VotingRights = request.VotingRights.Or(member.VotingRights);
        members.Update(member);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<MemberHouseholdDto>(member);
    }
}
