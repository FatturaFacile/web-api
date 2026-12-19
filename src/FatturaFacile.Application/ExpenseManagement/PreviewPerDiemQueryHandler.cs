// <copyright file="PreviewPerDiemQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Handles <see cref="PreviewPerDiemQuery"/>.</summary>
/// <param name="actors">The actors.</param>
/// <param name="perDiems">The per-diem service.</param>
public sealed class PreviewPerDiemQueryHandler(ExpenseActors actors, ExpensePerDiemService perDiems)
    : IRequestHandler<PreviewPerDiemQuery, ExpensePerDiemPreviewDto>
{
    /// <inheritdoc/>
    public async Task<ExpensePerDiemPreviewDto> Handle(PreviewPerDiemQuery request, CancellationToken cancellationToken)
    {
        await actors.EnsureMemberAsync(cancellationToken).ConfigureAwait(false);
        return await perDiems.PreviewAsync(request, cancellationToken).ConfigureAwait(false);
    }
}
