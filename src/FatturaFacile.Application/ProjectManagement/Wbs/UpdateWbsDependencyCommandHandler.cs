// <copyright file="UpdateWbsDependencyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Wbs;

/// <summary>Handles <see cref="UpdateWbsDependencyCommand"/>.</summary>
/// <param name="book">The WBS book.</param>
/// <param name="dependencies">The links.</param>
/// <param name="journal">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateWbsDependencyCommandHandler(
    WbsBook book,
    IRepository<PrjWbsDependency> dependencies,
    PrjJournal journal,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<UpdateWbsDependencyCommand, WbsDependencyDto>
{
    /// <inheritdoc/>
    public Task<WbsDependencyDto> Handle(UpdateWbsDependencyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WbsDependencyDto> HandleCoreAsync(UpdateWbsDependencyCommand request, CancellationToken cancellationToken)
    {
        var tree = await book.OpenAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var link = tree.Links.FirstOrDefault(d => d.Id == request.DependencyId) ?? throw PrjErrors.WbsDependencyNotFound();
        var before = new Dictionary<string, object?>(StringComparer.Ordinal) { ["type"] = link.DependencyType, ["lag_days"] = link.LagDays };
        link.DependencyType = request.DependencyType.Value ?? link.DependencyType;
        link.LagDays = request.LagDays.Value ?? link.LagDays;
        _ = book.Reschedule(tree, tree.Links);
        dependencies.Update(link);
        var after = new Dictionary<string, object?>(StringComparer.Ordinal) { ["type"] = link.DependencyType, ["lag_days"] = link.LagDays };
        await journal.RecordAsync(tree.Project, "wbs_dependency_updated", "WBS dependency updated", before, after, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<WbsDependencyDto>(link);
    }
}
