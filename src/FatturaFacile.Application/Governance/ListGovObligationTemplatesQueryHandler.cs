// <copyright file="ListGovObligationTemplatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="ListGovObligationTemplatesQuery"/>.</summary>
/// <param name="obligations">The obligations.</param>
public sealed class ListGovObligationTemplatesQueryHandler(IRepository<GovObligation> obligations) : IRequestHandler<ListGovObligationTemplatesQuery, IReadOnlyList<GovObligationTemplateDto>>
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<GovObligationTemplateDto>> Handle(ListGovObligationTemplatesQuery request, CancellationToken cancellationToken)
    {
        var rows = await obligations.ListAsync(o => o.TemplateKey != null, cancellationToken).ConfigureAwait(false);
        var seeded = rows.Select(o => o.TemplateKey).ToHashSet(StringComparer.Ordinal);
        return
        [
            .. GovObligationTemplates.All.Select(t => new GovObligationTemplateDto(
                t.Key, t.Framework, t.Jurisdiction, t.Title, t.Description, t.LegalReference, t.Recurrence, t.ReminderDays, seeded.Contains(t.Key))),
        ];
    }
}
