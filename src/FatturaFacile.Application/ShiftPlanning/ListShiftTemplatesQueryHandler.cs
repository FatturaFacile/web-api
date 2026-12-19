// <copyright file="ListShiftTemplatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ShiftPlanning;
using MediatR;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Handles <see cref="ListShiftTemplatesQuery"/>.</summary>
/// <param name="templates">The templates.</param>
public sealed class ListShiftTemplatesQueryHandler(IRepository<RosterShiftTemplate> templates)
    : IRequestHandler<ListShiftTemplatesQuery, IReadOnlyList<RosterTemplateDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<RosterTemplateDto>> Handle(ListShiftTemplatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<RosterTemplateDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var found = await templates.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(t => t.StartTime).ThenBy(t => t.Code, StringComparer.Ordinal).Select(RosterViews.TemplateOf)];
    }
}
