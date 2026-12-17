// <copyright file="RemoveWbsDependencyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Wbs;

/// <summary>Handles <see cref="RemoveWbsDependencyCommand"/>.</summary>
/// <param name="book">The WBS book.</param>
/// <param name="dependencies">The links.</param>
/// <param name="journal">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RemoveWbsDependencyCommandHandler(
    WbsBook book,
    IRepository<PrjWbsDependency> dependencies,
    PrjJournal journal,
    IUnitOfWork unitOfWork) : IRequestHandler<RemoveWbsDependencyCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(RemoveWbsDependencyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(RemoveWbsDependencyCommand request, CancellationToken cancellationToken)
    {
        var tree = await book.OpenAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var link = tree.Links.FirstOrDefault(d => d.Id == request.DependencyId) ?? throw PrjErrors.WbsDependencyNotFound();
        dependencies.Remove(link);
        _ = book.Reschedule(tree, [.. tree.Links.Where(d => d.Id != link.Id)]);
        var before = new Dictionary<string, object?>(StringComparer.Ordinal) { ["dependency_id"] = link.Id };
        await journal.RecordAsync(tree.Project, "wbs_dependency_deleted", "WBS dependency deleted", before, after: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
