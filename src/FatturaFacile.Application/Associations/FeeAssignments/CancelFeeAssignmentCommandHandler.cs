// <copyright file="CancelFeeAssignmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.FeeAssignments;

/// <summary>Handles <see cref="CancelFeeAssignmentCommand"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="assignments">The assignments.</param>
/// <param name="instalments">The instalments.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CancelFeeAssignmentCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationFeeAssignment> assignments,
    IRepository<AssociationFeeInstalment> instalments,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CancelFeeAssignmentCommand, FeeAssignmentDto>
{
    /// <inheritdoc/>
    public Task<FeeAssignmentDto> Handle(CancelFeeAssignmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FeeAssignmentDto> HandleCoreAsync(CancelFeeAssignmentCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireFinanceAsync(cancellationToken).ConfigureAwait(false);
        var assignment = await assignments.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Fee assignment not found.");
        assignment.Status = AssociationFeeAssignment.CancelledStatus;
        assignments.Update(assignment);

        var schedule = await instalments.ListAsync(i => i.FeeAssignmentId == assignment.Id, cancellationToken).ConfigureAwait(false);
        List<AssociationFeeInstalment> current = [];
        foreach (var row in schedule)
        {
            if (!string.Equals(row.Status, AssociationFeeInstalment.OpenStatus, StringComparison.Ordinal))
            {
                current.Add(row);
                continue;
            }

            var instalment = await instalments.GetByIdAsync(row.Id, cancellationToken).ConfigureAwait(false)
                ?? throw AssociationErrors.NotFound("Fee instalment not found.");
            instalment.Status = AssociationFeeInstalment.CancelledStatus;
            instalments.Update(instalment);
            current.Add(instalment);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return FeeAssignmentMapping.ToDto(assignment, current);
    }
}
