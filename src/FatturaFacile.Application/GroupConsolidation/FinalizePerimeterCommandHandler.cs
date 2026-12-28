// <copyright file="FinalizePerimeterCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Handles <see cref="FinalizePerimeterCommand"/>.</summary>
/// <param name="lines">The lines.</param>
/// <param name="views">The views.</param>
/// <param name="auditor">The auditor.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
/// <param name="time">The time.</param>
public sealed class FinalizePerimeterCommandHandler(IRepository<EliminationJournalLine> lines, PerimeterViews views, PerimeterAuditor auditor, IUnitOfWork unitOfWork, TimeProvider time)
    : IRequestHandler<FinalizePerimeterCommand, PerimeterDto>
{
    /// <inheritdoc/>
    public Task<PerimeterDto> Handle(FinalizePerimeterCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PerimeterDto> HandleCoreAsync(FinalizePerimeterCommand request, CancellationToken cancellationToken)
    {
        var perimeter = await views.RequireAsync(request.PerimeterId, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(perimeter.Status, GroupConsolidationVocabulary.StatusEliminated, StringComparison.Ordinal))
        {
            throw GroupConsolidationErrors.PerimeterNotExecuted();
        }

        var variances = (await lines.ListAsync(l => l.PerimeterId == perimeter.Id && l.IsVariance, cancellationToken).ConfigureAwait(false)).Count;
        if (variances > 0 && !request.Force)
        {
            throw GroupConsolidationErrors.UnresolvedVariances(variances);
        }

        perimeter.Status = GroupConsolidationVocabulary.StatusFinalized;
        perimeter.FinalizedAt = time.GetUtcNow().UtcDateTime;
        await auditor.RecordAsync(perimeter.Id, "finalized", new { variances, forced = request.Force }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await views.ViewAsync(perimeter, cancellationToken).ConfigureAwait(false);
    }
}
