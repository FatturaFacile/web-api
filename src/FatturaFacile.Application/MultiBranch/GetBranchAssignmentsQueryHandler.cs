// <copyright file="GetBranchAssignmentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Handles <see cref="GetBranchAssignmentsQuery"/>.</summary>
/// <param name="views">The assignments.</param>
public sealed class GetBranchAssignmentsQueryHandler(BranchAssignmentViews views) : IRequestHandler<GetBranchAssignmentsQuery, IReadOnlyList<BranchAssignmentDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<BranchAssignmentDto>> Handle(GetBranchAssignmentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<BranchAssignmentDto>> HandleCoreAsync(GetBranchAssignmentsQuery request, CancellationToken cancellationToken)
    {
        await views.EnsureMemberAsync(request.UserId, cancellationToken).ConfigureAwait(false);
        return await views.ForUserAsync(request.UserId, cancellationToken).ConfigureAwait(false);
    }
}
