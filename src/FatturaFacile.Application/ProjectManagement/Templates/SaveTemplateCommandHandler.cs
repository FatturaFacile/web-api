// <copyright file="SaveTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Templates;

/// <summary>Handles <see cref="SaveTemplateCommand"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="projects">The project book.</param>
/// <param name="templates">The templates.</param>
/// <param name="nodes">The nodes.</param>
/// <param name="dependencies">The links.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveTemplateCommandHandler(
    PrjAccess access,
    ProjectBook projects,
    IRepository<PrjTemplate> templates,
    IRepository<PrjWbsNode> nodes,
    IRepository<PrjWbsDependency> dependencies,
    IUnitOfWork unitOfWork) : IRequestHandler<SaveTemplateCommand, ProjectTemplateDto>
{
    /// <inheritdoc/>
    public Task<ProjectTemplateDto> Handle(SaveTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TemplateStructure> CaptureAsync(Guid projectId, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(projectId, cancellationToken).ConfigureAwait(false);
        var found = await nodes.ListAsync(n => n.ProjectId == project.Id, cancellationToken).ConfigureAwait(false);
        if (found.Count == 0)
        {
            throw PrjErrors.TemplateNeedsNodes();
        }

        var links = await dependencies.ListAsync(d => d.ProjectId == project.Id, cancellationToken).ConfigureAwait(false);
        return TemplateStructures.Capture(project, found, links);
    }

    private async Task<ProjectTemplateDto> HandleCoreAsync(SaveTemplateCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var code = request.Code.Value!;
        if (await templates.AnyAsync(t => t.Code == code, cancellationToken).ConfigureAwait(false))
        {
            throw PrjErrors.TemplateCodeUsed();
        }

        var structure = request.SourceProjectId.Value is { } source
            ? await CaptureAsync(source, cancellationToken).ConfigureAwait(false)
            : TemplateStructures.Parse(request.Structure!)!;
        var template = new PrjTemplate
        {
            Code = code,
            Name = request.Name.Value!,
            Description = request.Description.Value,
            Structure = TemplateStructures.Write(structure),
        };
        await templates.AddAsync(template, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return TemplateDescriptions.Describe(template);
    }
}
