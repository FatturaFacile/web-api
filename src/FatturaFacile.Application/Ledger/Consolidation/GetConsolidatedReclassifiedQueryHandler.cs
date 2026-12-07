// <copyright file="GetConsolidatedReclassifiedQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Handles <see cref="GetConsolidatedReclassifiedQuery"/>.
/// </summary>
/// <param name="statements">The consolidated statements.</param>
public sealed class GetConsolidatedReclassifiedQueryHandler(ConsolidatedStatementService statements)
    : IRequestHandler<GetConsolidatedReclassifiedQuery, ConsolidatedReclassifiedDto>
{
    /// <inheritdoc/>
    public Task<ConsolidatedReclassifiedDto> Handle(GetConsolidatedReclassifiedQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return statements.ReclassifiedAsync(request.RunId, request.SchemeId!.Value, cancellationToken);
    }
}
