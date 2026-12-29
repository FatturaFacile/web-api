// <copyright file="AssignSocialRoleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;
using MediatR;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>Handles <see cref="AssignSocialRoleCommand"/>.</summary>
/// <param name="gate">The capabilities.</param>
/// <param name="members">The people.</param>
/// <param name="socialRoles">The offices.</param>
/// <param name="offices">The offices held.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AssignSocialRoleCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMember> members,
    IRepository<AssociationSocialRole> socialRoles,
    IRepository<AssociationMemberSocialRole> offices,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AssignSocialRoleCommand, MemberSocialRoleDto>
{
    /// <inheritdoc/>
    public Task<MemberSocialRoleDto> Handle(AssignSocialRoleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MemberSocialRoleDto> HandleCoreAsync(AssignSocialRoleCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var member = await members.GetByIdAsync(request.MemberId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Member not found.");
        var values = request.Fields;
        var role = await socialRoles.GetByIdAsync(AssociationInput.Id(values.SocialRoleId)!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw new ValidationException([new ValidationFailure("social_role_id", "The selected value does not exist.")]);
        var from = AssociationInput.Day(values.ValidFrom)!.Value;
        var to = AssociationInput.Day(values.ValidTo);
        var office = new AssociationMemberSocialRole { MemberId = member.Id, SocialRoleId = role.Id, ValidFrom = from, ValidTo = to, Notes = values.Notes };
        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            var last = to ?? DateOnly.MaxValue;
            if (role.IsSingleHolder
                && await offices.AnyAsync(o => o.SocialRoleId == role.Id && (o.ValidTo == null || o.ValidTo >= from) && o.ValidFrom <= last, cancellationToken).ConfigureAwait(false))
            {
                throw AssociationErrors.Conflict("associations.role_already_held", "Somebody else holds this office in the period.");
            }

            await offices.AddAsync(office, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        }

        return new MemberSocialRoleDto(office.Id, role.Id, role.Code, role.Name, from, to, office.Notes);
    }
}
