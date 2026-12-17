// <copyright file="InstantiatePflTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Handles <see cref="InstantiatePflTemplateCommand"/>.</summary>
/// <param name="projects">The portfolio projects.</param>
/// <param name="nodes">The WBS nodes.</param>
/// <param name="dependencies">The links.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="clock">The clock.</param>
public sealed class InstantiatePflTemplateCommandHandler(
    IRepository<PflProject> projects,
    IRepository<PflWbsNode> nodes,
    IRepository<PflDependency> dependencies,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    TimeProvider clock) : IRequestHandler<InstantiatePflTemplateCommand, PflProjectDto>
{
    /// <inheritdoc/>
    public Task<PflProjectDto> Handle(InstantiatePflTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PflProjectDto> HandleCoreAsync(InstantiatePflTemplateCommand request, CancellationToken cancellationToken)
    {
        var template = await projects.GetByIdAsync(request.TemplateId, cancellationToken).ConfigureAwait(false);
        if (template is not { IsTemplate: true })
        {
            throw PflErrors.TemplateNotFound();
        }

        var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        var (project, offset) = PflTemplateCopy.Project(template, request, today);
        var sourceNodes = await nodes.ListAsync(n => n.ProjectId == template.Id, cancellationToken).ConfigureAwait(false);
        var sourceLinks = await dependencies.ListAsync(d => d.ProjectId == template.Id, cancellationToken).ConfigureAwait(false);
        var copies = PflTemplateCopy.Nodes(project, sourceNodes.OrderBy(n => n.SortOrder).ThenBy(n => n.Id), offset);
        var links = PflTemplateCopy.Dependencies(project, sourceLinks, copies);
        List<PflWbsNode> added = [.. copies.Values];
        PflRollup.Recalculate(project, added);
        PflCriticalPath.Recalculate(added, links);
        await projects.AddAsync(project, cancellationToken).ConfigureAwait(false);
        foreach (var node in added)
        {
            await nodes.AddAsync(node, cancellationToken).ConfigureAwait(false);
        }

        foreach (var link in links)
        {
            await dependencies.AddAsync(link, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<PflProjectDto>(project);
    }
}
