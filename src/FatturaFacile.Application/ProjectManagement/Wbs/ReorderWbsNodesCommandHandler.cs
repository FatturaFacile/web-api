// <copyright file="ReorderWbsNodesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Wbs;

/// <summary>Handles <see cref="ReorderWbsNodesCommand"/>.</summary>
/// <param name="book">The WBS book.</param>
/// <param name="nodes">The nodes.</param>
/// <param name="journal">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ReorderWbsNodesCommandHandler(
    WbsBook book,
    IRepository<PrjWbsNode> nodes,
    PrjJournal journal,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<ReorderWbsNodesCommand, IReadOnlyList<WbsNodeDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<WbsNodeDto>> Handle(ReorderWbsNodesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static int CompareCodes(string left, string right)
    {
        var first = left.Split('.');
        var second = right.Split('.');
        for (var index = 0; index < Math.Min(first.Length, second.Length); index++)
        {
            var result = int.Parse(first[index], CultureInfo.InvariantCulture).CompareTo(int.Parse(second[index], CultureInfo.InvariantCulture));
            if (result != 0)
            {
                return result;
            }
        }

        return first.Length.CompareTo(second.Length);
    }

    private async Task<IReadOnlyList<WbsNodeDto>> HandleCoreAsync(ReorderWbsNodesCommand request, CancellationToken cancellationToken)
    {
        var tree = await book.OpenAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        foreach (var move in request.Nodes)
        {
            var node = tree.Nodes.FirstOrDefault(n => n.Id == move.Id) ?? throw PrjErrors.WbsMovedNodeNotInProject();
            var parentId = move.ParentNodeId.Or(node.ParentNodeId);
            if (parentId != node.ParentNodeId || move.SortOrder.HasValue)
            {
                tree.Move(node, parentId, move.SortOrder);
            }
        }

        WbsScheduler.Refresh(tree.Project, [.. tree.Nodes], tree.Links);
        foreach (var item in tree.Nodes)
        {
            nodes.Update(item);
        }

        await journal.RecordAsync(
            tree.Project,
            "wbs_reordered",
            $"WBS reordered ({request.Nodes.Count} moves)",
            before: null,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["moves"] = request.Nodes.Count },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var ordered = tree.Nodes.OrderBy(n => n.WbsCode, Comparer<string>.Create(CompareCodes));
        return mapper.Map<List<WbsNodeDto>>(ordered.ToList());
    }
}
