// <copyright file="ListTemplatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Templates;

/// <summary>Handles <see cref="ListTemplatesQuery"/>.</summary>
/// <param name="templates">The templates.</param>
public sealed class ListTemplatesQueryHandler(
    IRepository<PrjTemplate> templates) : IRequestHandler<ListTemplatesQuery, IReadOnlyList<ProjectTemplateDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ProjectTemplateDto>> Handle(ListTemplatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<ProjectTemplateDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var found = await templates.ListAsync(t => t.IsActive, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(t => t.Name, StringComparer.OrdinalIgnoreCase).Select(TemplateDescriptions.Describe)];
    }
}
