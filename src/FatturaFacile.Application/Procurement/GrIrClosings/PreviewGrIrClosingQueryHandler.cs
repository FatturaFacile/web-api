// <copyright file="PreviewGrIrClosingQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Procurement.GrIrClosings;

/// <summary>
/// Handles <see cref="PreviewGrIrClosingQuery"/>.
/// </summary>
/// <param name="closer">The period closer.</param>
public sealed class PreviewGrIrClosingQueryHandler(GrIrPeriodCloser closer) : IRequestHandler<PreviewGrIrClosingQuery, GrIrClosingPreviewDto>
{
    /// <inheritdoc/>
    public Task<GrIrClosingPreviewDto> Handle(PreviewGrIrClosingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return closer.PreviewAsync(request.Period!, cancellationToken);
    }
}
