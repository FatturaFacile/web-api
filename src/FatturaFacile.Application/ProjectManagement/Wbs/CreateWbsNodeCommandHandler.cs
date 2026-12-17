// <copyright file="CreateWbsNodeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Wbs;

/// <summary>Handles <see cref="CreateWbsNodeCommand"/>.</summary>
/// <param name="book">The WBS book.</param>
/// <param name="nodes">The nodes.</param>
/// <param name="journal">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateWbsNodeCommandHandler(
    WbsBook book,
    IRepository<PrjWbsNode> nodes,
    PrjJournal journal,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<CreateWbsNodeCommand, WbsNodeDto>
{
    /// <inheritdoc/>
    public Task<WbsNodeDto> Handle(CreateWbsNodeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WbsNodeDto> HandleCoreAsync(CreateWbsNodeCommand request, CancellationToken cancellationToken)
    {
        var tree = await book.OpenAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        await book.CheckAssigneeAsync(request, cancellationToken).ConfigureAwait(false);
        var parentId = request.ParentNodeId.Value;
        if (parentId is { } parent)
        {
            tree.EnsureCanHaveChildren(parent);
        }

        var node = new PrjWbsNode { ProjectId = tree.Project.Id, ParentNodeId = parentId };
        WbsTree.Apply(node, request);
        node.AssignCompany(tree.Project.CompanyId);
        tree.Place(node, request.SortOrder.Value);
        var existing = tree.Nodes.ToList();
        tree.Nodes.Add(node);
        WbsScheduler.Refresh(tree.Project, [.. tree.Nodes], tree.Links);
        await nodes.AddAsync(node, cancellationToken).ConfigureAwait(false);
        existing.ForEach(nodes.Update);
        await journal.RecordAsync(
            tree.Project,
            "wbs_node_created",
            $"WBS node {node.Title} created",
            before: null,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["node_id"] = node.Id, ["parent_node_id"] = parentId },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<WbsNodeDto>(node);
    }
}
