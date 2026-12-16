// <copyright file="PreviewPickingShortQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PickingTasks;

/// <summary>
/// What a short pick would post ("POST /api/v1/wms/picking/task-lines/{id}/short/preview"); nothing is changed.
/// </summary>
/// <param name="LineId">The stop.</param>
public sealed record PreviewPickingShortQuery(Guid LineId) : IQuery<PickingShortPreviewDto>
{
    /// <summary>Gets the quantity found.</summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>Gets why less was found; it is not needed for a preview.</summary>
    public Optional<string?> Reason { get; init; }
}
