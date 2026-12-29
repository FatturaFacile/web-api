// <copyright file="AssignRegistryTypeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;
using MediatR;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>Handles <see cref="AssignRegistryTypeCommand"/>.</summary>
/// <param name="gate">The capabilities.</param>
/// <param name="members">The people.</param>
/// <param name="registryTypes">The registry types.</param>
/// <param name="years">The years.</param>
/// <param name="assignments">The assignments.</param>
/// <param name="timeProvider">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AssignRegistryTypeCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMember> members,
    IRepository<AssociationRegistryType> registryTypes,
    IRepository<AssociationYear> years,
    IRepository<AssociationRegistryAssignment> assignments,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AssignRegistryTypeCommand, MemberRegistryAssignmentDto>
{
    /// <inheritdoc/>
    public Task<MemberRegistryAssignmentDto> Handle(AssignRegistryTypeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MemberRegistryAssignmentDto> HandleCoreAsync(AssignRegistryTypeCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var member = await members.GetByIdAsync(request.MemberId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Member not found.");
        var values = request.Fields;
        var type = await registryTypes.GetByIdAsync(AssociationInput.Id(values.RegistryTypeId)!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw new ValidationException([new ValidationFailure("registry_type_id", "The selected value does not exist.")]);
        var yearId = AssociationInput.Id(values.YearId);
        if (yearId is { } wanted && !await years.AnyAsync(y => y.Id == wanted, cancellationToken).ConfigureAwait(false))
        {
            throw new ValidationException([new ValidationFailure("year_id", "The selected value does not exist.")]);
        }

        var assignment = new AssociationRegistryAssignment
        {
            MemberId = member.Id,
            RegistryTypeId = type.Id,
            YearId = yearId,
            ValidFrom = AssociationInput.Day(values.ValidFrom) ?? DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime),
            ValidTo = AssociationInput.Day(values.ValidTo),
            Notes = values.Notes,
        };
        await assignments.AddAsync(assignment, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new MemberRegistryAssignmentDto(assignment.Id, type.Id, type.Code, type.Name, assignment.YearId, assignment.ValidFrom, assignment.ValidTo);
    }
}
