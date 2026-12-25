// <copyright file="SaveBranchAssignmentsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Handles <see cref="SaveBranchAssignmentsCommand"/>.</summary>
/// <param name="assignments">The assignments.</param>
/// <param name="branches">The branches.</param>
/// <param name="views">The assignment views.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveBranchAssignmentsCommandHandler(
    IRepository<UserBranchAssignment> assignments,
    IRepository<Branch> branches,
    BranchAssignmentViews views,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveBranchAssignmentsCommand, IReadOnlyList<BranchAssignmentDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<BranchAssignmentDto>> Handle(SaveBranchAssignmentsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<BranchAssignmentDto>> HandleCoreAsync(SaveBranchAssignmentsCommand request, CancellationToken cancellationToken)
    {
        await views.EnsureMemberAsync(request.UserId, cancellationToken).ConfigureAwait(false);
        var rows = request.Assignments!;
        var ids = rows.Where(r => r.BranchId is not null).Select(r => r.BranchId!.Value).Distinct().ToList();
        var known = (await branches.ListAsync(b => ids.Contains(b.Id), cancellationToken).ConfigureAwait(false)).Select(b => b.Id).ToHashSet();
        var errors = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
        for (var index = 0; index < rows.Count; index++)
        {
            if (rows[index].BranchId is { } id && !known.Contains(id))
            {
                var field = string.Create(System.Globalization.CultureInfo.InvariantCulture, $"assignments.{index}.branch_id");
                errors[field] = [$"The selected {field} is invalid."];
            }
        }

        if (errors.Count > 0)
        {
            throw new RequestValidationException(errors);
        }

        if (rows.Where(r => r.IsDefaultBranch).Skip(1).Any())
        {
            throw MultiBranchErrors.DefaultBranchAmbiguous();
        }

        var userId = request.UserId;
        foreach (var current in await assignments.ListAsync(a => a.UserId == userId, cancellationToken).ConfigureAwait(false))
        {
            assignments.Remove(current);
        }

        foreach (var row in rows)
        {
            await assignments.AddAsync(new UserBranchAssignment(userId, row.BranchId, row.IsDefaultBranch, row.CanViewAllBranches), cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await views.ForUserAsync(userId, cancellationToken).ConfigureAwait(false);
    }
}
