// <copyright file="ListLabelPresetsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Inventory.Labels;

/// <summary>
/// Handles <see cref="ListLabelPresetsQuery"/>.
/// </summary>
/// <param name="registry">The preset registry.</param>
public sealed class ListLabelPresetsQueryHandler(LabelPresetRegistry registry) : IRequestHandler<ListLabelPresetsQuery, IReadOnlyList<LabelPresetDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<LabelPresetDto>> Handle(ListLabelPresetsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return registry.ListAsync(cancellationToken);
    }
}
