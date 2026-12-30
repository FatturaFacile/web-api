// <copyright file="RenewMembershipCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;
using MediatR;

namespace FatturaFacile.Application.Associations.Memberships;

/// <summary>Handles <see cref="RenewMembershipCommand"/>.</summary>
/// <param name="gate">The capabilities.</param>
/// <param name="members">The people.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="membershipTypes">The types.</param>
/// <param name="years">The years.</param>
/// <param name="activator">The activator.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RenewMembershipCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMember> members,
    IRepository<AssociationMembership> memberships,
    IRepository<AssociationMembershipType> membershipTypes,
    IRepository<AssociationYear> years,
    AssociationMembershipActivator activator,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RenewMembershipCommand, MembershipDto>
{
    /// <inheritdoc/>
    public Task<MembershipDto> Handle(RenewMembershipCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MembershipDto> HandleCoreAsync(RenewMembershipCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var previous = await memberships.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Membership not found.");
        var values = request.Fields;
        var year = await years.GetByIdAsync(AssociationInput.Id(values.YearId)!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw new ValidationException([new ValidationFailure("year_id", "The selected value does not exist.")]);
        var typeId = AssociationInput.Id(values.MembershipTypeId) ?? previous.MembershipTypeId;
        var type = await membershipTypes.GetByIdAsync(typeId, cancellationToken).ConfigureAwait(false)
            ?? throw new ValidationException([new ValidationFailure("membership_type_id", "The selected value does not exist.")]);
        var previousYear = await years.GetByIdAsync(previous.YearId, cancellationToken).ConfigureAwait(false);
        if (year.StartsOn <= (previousYear?.StartsOn ?? previous.ValidFrom))
        {
            throw AssociationErrors.RuleViolation("associations.renewal_needs_later_year", "A renewal needs a later year.");
        }

        var exists = await memberships
            .AnyAsync(m => m.MemberId == previous.MemberId && m.YearId == year.Id && m.Status != "rejected" && m.Status != "ceased", cancellationToken)
            .ConfigureAwait(false);
        if (exists)
        {
            throw AssociationErrors.Conflict("associations.membership_already_exists", "The person already has a membership in that year.");
        }

        var member = await members.GetByIdAsync(previous.MemberId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Member not found.");
        var renewed = new AssociationMembership
        {
            MemberId = previous.MemberId,
            YearId = year.Id,
            MembershipTypeId = type.Id,
            CardNumber = previous.CardNumber,
            CardSequence = previous.CardSequence,
            ValidFrom = year.StartsOn,
            ValidTo = year.EndsOn,
            RenewedFromId = previous.Id,
        };
        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            await memberships.AddAsync(renewed, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            if (values.Activate ?? true)
            {
                await activator.ActivateAsync(renewed, type, member, cancellationToken).ConfigureAwait(false);
                _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            }

            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        }

        return MembershipMapping.ToDto(renewed, type, year);
    }
}
