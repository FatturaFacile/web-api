// <copyright file="ListGroupChartPresetsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GroupConsolidation;
using MediatR;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Handles <see cref="ListGroupChartPresetsQuery"/>.</summary>
public sealed class ListGroupChartPresetsQueryHandler
    : IRequestHandler<ListGroupChartPresetsQuery, IReadOnlyList<GroupChartPresetDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<GroupChartPresetDto>> Handle(ListGroupChartPresetsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static Task<IReadOnlyList<GroupChartPresetDto>> HandleCoreAsync(ListGroupChartPresetsQuery request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        IReadOnlyList<GroupChartPresetDto> presets =
        [
            .. GroupConsolidationVocabulary.Standards
                .Where(s => string.IsNullOrEmpty(request.Standard) || string.Equals(s, request.Standard, StringComparison.Ordinal))
                .Select(s => new GroupChartPresetDto { Standard = s, Accounts = GroupChartOfAccounts.Accounts }),
        ];
        return Task.FromResult(presets);
    }
}
