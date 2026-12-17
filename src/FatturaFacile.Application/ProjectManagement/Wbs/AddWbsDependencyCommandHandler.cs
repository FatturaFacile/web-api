// <copyright file="AddWbsDependencyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Wbs;

/// <summary>Handles <see cref="AddWbsDependencyCommand"/>.</summary>
/// <param name="book">The WBS book.</param>
/// <param name="dependencies">The links.</param>
/// <param name="journal">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class AddWbsDependencyCommandHandler(
    WbsBook book,
    IRepository<PrjWbsDependency> dependencies,
    PrjJournal journal,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<AddWbsDependencyCommand, WbsDependencyDto>
{
    /// <inheritdoc/>
    public Task<WbsDependencyDto> Handle(AddWbsDependencyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WbsDependencyDto> HandleCoreAsync(AddWbsDependencyCommand request, CancellationToken cancellationToken)
    {
        var tree = await book.OpenAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var predecessor = request.PredecessorNodeId.Value!.Value;
        var successor = request.SuccessorNodeId.Value!.Value;
        tree.EnsureLeaf(predecessor, "predecessor_node_id");
        tree.EnsureLeaf(successor, "successor_node_id");
        if (tree.Links.Any(d => d.PredecessorNodeId == predecessor && d.SuccessorNodeId == successor))
        {
            throw PrjErrors.WbsDependencyExists();
        }

        var link = new PrjWbsDependency
        {
            ProjectId = tree.Project.Id,
            PredecessorNodeId = predecessor,
            SuccessorNodeId = successor,
            DependencyType = request.DependencyType.Value ?? "FS",
            LagDays = request.LagDays.Value ?? 0,
        };
        link.AssignCompany(tree.Project.CompanyId);
        _ = book.Reschedule(tree, [.. tree.Links, link]);
        await dependencies.AddAsync(link, cancellationToken).ConfigureAwait(false);
        var after = new Dictionary<string, object?>(StringComparer.Ordinal) { ["dependency_id"] = link.Id, ["type"] = link.DependencyType, ["lag_days"] = link.LagDays };
        await journal.RecordAsync(tree.Project, "wbs_dependency_created", "WBS dependency created", before: null, after, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<WbsDependencyDto>(link);
    }
}
