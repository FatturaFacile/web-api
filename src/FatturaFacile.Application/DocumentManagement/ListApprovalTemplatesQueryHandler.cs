// <copyright file="ListApprovalTemplatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="ListApprovalTemplatesQuery"/>.</summary>
/// <param name="templates">The approval templates.</param>
/// <param name="access">The access rules.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ListApprovalTemplatesQueryHandler(IRepository<DmsApprovalTemplate> templates, DmsAccess access, DmsApprovalPresenter presenter)
    : IRequestHandler<ListApprovalTemplatesQuery, IReadOnlyList<DmsApprovalTemplateDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<DmsApprovalTemplateDto>> Handle(ListApprovalTemplatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<DmsApprovalTemplateDto>> HandleCoreAsync(ListApprovalTemplatesQuery request, CancellationToken cancellationToken)
    {
        _ = await access.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var rows = request.ActiveOnly
            ? await templates.ListAsync(t => t.IsActive, cancellationToken).ConfigureAwait(false)
            : await templates.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return await presenter.PresentTemplatesAsync([.. rows.OrderBy(t => t.Name, StringComparer.Ordinal).ThenBy(t => t.Id)], cancellationToken).ConfigureAwait(false);
    }
}
