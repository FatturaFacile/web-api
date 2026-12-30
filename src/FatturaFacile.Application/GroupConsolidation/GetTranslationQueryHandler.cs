// <copyright file="GetTranslationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Handles <see cref="GetTranslationQuery"/>.</summary>
/// <param name="runs">The runs.</param>
/// <param name="nodes">The nodes.</param>
/// <param name="views">The views.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetTranslationQueryHandler(IRepository<CurrencyTranslationRun> runs, IRepository<OwnershipNode> nodes, PerimeterViews views, IMapper mapper)
    : IRequestHandler<GetTranslationQuery, IReadOnlyList<TranslationDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<TranslationDto>> Handle(GetTranslationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<TranslationDto>> HandleCoreAsync(GetTranslationQuery request, CancellationToken cancellationToken)
    {
        var perimeter = await views.RequireAsync(request.PerimeterId, cancellationToken).ConfigureAwait(false);
        if (string.Equals(perimeter.Status, GroupConsolidationVocabulary.StatusDraft, StringComparison.Ordinal))
        {
            throw GroupConsolidationErrors.ConsolidationNotExecuted();
        }

        var names = (await nodes.ListAsync(n => n.PerimeterId == perimeter.Id, cancellationToken).ConfigureAwait(false)).ToDictionary(n => n.Id, n => n.Name);
        var stored = await runs.ListAsync(r => r.PerimeterId == perimeter.Id, cancellationToken).ConfigureAwait(false);
        return
        [
            .. stored.Select(r => mapper.Map<TranslationDto>(r) with
            {
                NodeName = names.GetValueOrDefault(r.NodeId) ?? string.Empty,
                Lines = request.IncludeLines ? GroupRunStore.ReadLines(r.LinesJson) : null,
            }).OrderBy(t => t.NodeName, StringComparer.Ordinal),
        ];
    }
}
