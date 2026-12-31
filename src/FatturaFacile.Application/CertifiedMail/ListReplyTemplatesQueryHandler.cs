// <copyright file="ListReplyTemplatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CertifiedMail;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>Handles <see cref="ListReplyTemplatesQuery"/>.</summary>
/// <param name="templates">The templates.</param>
public sealed class ListReplyTemplatesQueryHandler(IRepository<CertifiedReplyTemplate> templates)
    : IRequestHandler<ListReplyTemplatesQuery, IReadOnlyList<ReplyTemplateDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ReplyTemplateDto>> Handle(ListReplyTemplatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool Accepts(string? wanted, string actual) => wanted is null || string.Equals(wanted, actual, StringComparison.Ordinal);

    private static bool Matches(CertifiedReplyTemplate template, ListReplyTemplatesQuery request)
    {
        var shown = request.IncludeInactive || template.IsActive;
        var placed = Accepts(request.Jurisdiction, template.Jurisdiction) && Accepts(request.Locale, template.Locale);
        return shown && placed
            && (request.Category is null || CertifiedMailJson.ReadList(template.ApplicableCategories).Contains(request.Category, StringComparer.Ordinal));
    }

    private async Task<IReadOnlyList<ReplyTemplateDto>> HandleCoreAsync(ListReplyTemplatesQuery request, CancellationToken cancellationToken)
    {
        var rows = await templates.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return rows.Where(t => Matches(t, request))
            .OrderBy(t => t.Jurisdiction, StringComparer.Ordinal)
            .ThenBy(t => t.Code, StringComparer.Ordinal)
            .ThenBy(t => t.Locale, StringComparer.Ordinal)
            .Select(ReplyTemplateViews.ToView)
            .ToList();
    }
}
