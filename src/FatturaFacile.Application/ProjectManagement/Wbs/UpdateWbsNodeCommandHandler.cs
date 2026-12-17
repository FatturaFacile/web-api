// <copyright file="UpdateWbsNodeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Wbs;

/// <summary>Handles <see cref="UpdateWbsNodeCommand"/>.</summary>
/// <param name="book">The WBS book.</param>
/// <param name="nodes">The nodes.</param>
/// <param name="journal">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateWbsNodeCommandHandler(
    WbsBook book,
    IRepository<PrjWbsNode> nodes,
    PrjJournal journal,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<UpdateWbsNodeCommand, WbsNodeDto>
{
    /// <inheritdoc/>
    public Task<WbsNodeDto> Handle(UpdateWbsNodeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WbsNodeDto> HandleCoreAsync(UpdateWbsNodeCommand request, CancellationToken cancellationToken)
    {
        var tree = await book.OpenAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var node = tree.Nodes.FirstOrDefault(n => n.Id == request.NodeId) ?? throw PrjErrors.WbsNodeNotFound();
        await book.CheckAssigneeAsync(request, cancellationToken).ConfigureAwait(false);
        WbsTree.Apply(node, request);
        if (string.Equals(node.NodeType, PrjVocabulary.WbsMilestone, StringComparison.Ordinal) && tree.Nodes.Any(n => n.ParentNodeId == node.Id))
        {
            throw PrjErrors.WbsMilestoneParent("node_type");
        }

        if (request.ParentNodeId.HasValue || request.SortOrder.HasValue)
        {
            tree.Move(node, request.ParentNodeId.Or(node.ParentNodeId), request.SortOrder.Value);
        }

        WbsScheduler.Refresh(tree.Project, [.. tree.Nodes], tree.Links);
        foreach (var item in tree.Nodes)
        {
            nodes.Update(item);
        }

        await journal.RecordAsync(
            tree.Project,
            "wbs_node_updated",
            $"WBS node {node.Title} updated",
            before: null,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["node_id"] = node.Id, ["parent_node_id"] = node.ParentNodeId },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<WbsNodeDto>(node);
    }
}
