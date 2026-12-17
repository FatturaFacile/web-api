// <copyright file="RaiseInspectionNonconformityCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Application.QualityMaintenance.Common;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Inspections;

/// <summary>Handles <see cref="RaiseInspectionNonconformityCommand"/>.</summary>
/// <param name="book">The inspection book.</param>
/// <param name="raiser">The non-conformity raiser.</param>
/// <param name="records">The non-conformity book.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RaiseInspectionNonconformityCommandHandler(InspectionBook book, InspectionNcrRaiser raiser, NonconformityBook records, IUnitOfWork unitOfWork) : IRequestHandler<RaiseInspectionNonconformityCommand, NonconformityDto>
{
    /// <inheritdoc/>
    public Task<NonconformityDto> Handle(RaiseInspectionNonconformityCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NonconformityDto> HandleCoreAsync(RaiseInspectionNonconformityCommand request, CancellationToken cancellationToken)
    {
        var inspection = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!QmcVocabulary.FinalInspectionStatuses.Contains(inspection.Status, StringComparer.Ordinal))
        {
            throw QmcErrors.InspectionNotCompleted(inspection.Status);
        }

        var record = await raiser.EnsureAsync(inspection, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await records.DescribeAsync(record, cancellationToken).ConfigureAwait(false);
    }
}
