// <copyright file="DeleteWbsNodeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Wbs;

/// <summary>Handles <see cref="DeleteWbsNodeCommand"/>.</summary>
/// <param name="book">The WBS book.</param>
/// <param name="nodes">The nodes.</param>
/// <param name="dependencies">The links.</param>
/// <param name="journal">The audit trail.</param>
/// <param name="time">The time entries.</param>
/// <param name="expenses">The expense report lines.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteWbsNodeCommandHandler(
    WbsBook book,
    IRepository<PrjWbsNode> nodes,
    IRepository<PrjWbsDependency> dependencies,
    PrjJournal journal,
    IRepository<PrjTimeEntry> time,
    IRepository<PrjExpenseItem> expenses,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteWbsNodeCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteWbsNodeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteWbsNodeCommand request, CancellationToken cancellationToken)
    {
        var tree = await book.OpenAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var node = tree.Nodes.FirstOrDefault(n => n.Id == request.NodeId) ?? throw PrjErrors.WbsNodeNotFound();
        var subtree = tree.Subtree(node.Id);
        var parents = tree.Nodes.Where(n => n.ParentNodeId.HasValue).Select(n => n.ParentNodeId!.Value).ToHashSet();
        if (tree.Nodes.Any(n => subtree.Contains(n.Id) && !parents.Contains(n.Id) && (n.ActualHours > 0m || n.ActualCost > 0m)))
        {
            throw PrjErrors.WbsNodeHasActuals();
        }

        var removedIds = subtree.ToList();
        if (await time.AnyAsync(t => t.WbsNodeId != null && removedIds.Contains(t.WbsNodeId.Value) && t.HoursWorked > 0m, cancellationToken).ConfigureAwait(false))
        {
            throw PrjErrors.WbsNodeHasActuals();
        }

        if (await expenses.AnyAsync(e => e.WbsNodeId != null && removedIds.Contains(e.WbsNodeId.Value), cancellationToken).ConfigureAwait(false))
        {
            throw PrjErrors.WbsNodeHasActuals();
        }

        var removedLinks = tree.Links.Where(d => subtree.Contains(d.PredecessorNodeId) || subtree.Contains(d.SuccessorNodeId)).ToList();
        removedLinks.ForEach(dependencies.Remove);
        foreach (var removed in tree.Nodes.Where(n => subtree.Contains(n.Id)))
        {
            nodes.Remove(removed);
        }

        var remaining = tree.Nodes.Where(n => !subtree.Contains(n.Id)).ToList();
        WbsScheduler.Refresh(tree.Project, remaining, [.. tree.Links.Except(removedLinks)]);
        foreach (var item in remaining)
        {
            nodes.Update(item);
        }

        await journal.RecordAsync(
            tree.Project,
            "wbs_node_deleted",
            string.Create(CultureInfo.InvariantCulture, $"WBS node {node.Title} deleted with {subtree.Count - 1} descendants"),
            before: null,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["node_id"] = node.Id },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
