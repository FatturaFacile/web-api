// <copyright file="CreateMembershipCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;
using MediatR;

namespace FatturaFacile.Application.Associations.Memberships;

/// <summary>Handles <see cref="CreateMembershipCommand"/>.</summary>
/// <param name="gate">The capabilities.</param>
/// <param name="members">The people.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="membershipTypes">The types.</param>
/// <param name="years">The years.</param>
/// <param name="activator">The activator.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateMembershipCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMember> members,
    IRepository<AssociationMembership> memberships,
    IRepository<AssociationMembershipType> membershipTypes,
    IRepository<AssociationYear> years,
    AssociationMembershipActivator activator,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateMembershipCommand, MembershipDto>
{
    /// <inheritdoc/>
    public Task<MembershipDto> Handle(CreateMembershipCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MembershipDto> HandleCoreAsync(CreateMembershipCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var values = request.Fields;
        var member = await members.GetByIdAsync(AssociationInput.Id(values.MemberId)!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw new ValidationException([new ValidationFailure("member_id", "The selected value does not exist.")]);
        var year = await years.GetByIdAsync(AssociationInput.Id(values.YearId)!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw new ValidationException([new ValidationFailure("year_id", "The selected value does not exist.")]);
        var type = await membershipTypes.GetByIdAsync(AssociationInput.Id(values.MembershipTypeId)!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw new ValidationException([new ValidationFailure("membership_type_id", "The selected value does not exist.")]);
        var membership = new AssociationMembership
        {
            MemberId = member.Id,
            YearId = year.Id,
            MembershipTypeId = type.Id,
            ValidFrom = year.StartsOn,
            ValidTo = year.EndsOn,
        };
        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            await memberships.AddAsync(membership, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            if (values.Activate)
            {
                await activator.ActivateAsync(membership, type, member, cancellationToken).ConfigureAwait(false);
                _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            }

            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        }

        return MembershipMapping.ToDto(membership, type, year);
    }
}
