// <copyright file="ReopenPerimeterCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Handles <see cref="ReopenPerimeterCommand"/>.</summary>
/// <param name="views">The views.</param>
/// <param name="auditor">The auditor.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
public sealed class ReopenPerimeterCommandHandler(PerimeterViews views, PerimeterAuditor auditor, IUnitOfWork unitOfWork)
    : IRequestHandler<ReopenPerimeterCommand, PerimeterDto>
{
    /// <inheritdoc/>
    public Task<PerimeterDto> Handle(ReopenPerimeterCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PerimeterDto> HandleCoreAsync(ReopenPerimeterCommand request, CancellationToken cancellationToken)
    {
        var perimeter = await views.RequireAsync(request.PerimeterId, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(perimeter.Status, GroupConsolidationVocabulary.StatusFinalized, StringComparison.Ordinal))
        {
            throw GroupConsolidationErrors.PerimeterNotFinalized();
        }

        perimeter.Status = GroupConsolidationVocabulary.StatusEliminated;
        perimeter.FinalizedAt = null;
        await auditor.RecordAsync(perimeter.Id, "reopened", new { }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await views.ViewAsync(perimeter, cancellationToken).ConfigureAwait(false);
    }
}
