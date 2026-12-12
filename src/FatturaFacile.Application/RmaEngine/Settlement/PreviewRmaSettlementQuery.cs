// <copyright file="PreviewRmaSettlementQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.RmaEngine.Settlement;

/// <summary>
/// Previews the settlement of an inspected return ("POST /api/v1/rma-engine/rmas/{id}/settlement/preview"); nothing is saved.
/// </summary>
public sealed record PreviewRmaSettlementQuery : IQuery<RmaSettlementPlanDto>
{
    /// <summary>Gets the return.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the decisions on the lines.</summary>
    public Optional<IReadOnlyList<RmaSettlementLineInput>?> Resolutions { get; init; }
}
