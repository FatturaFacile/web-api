// <copyright file="DeleteTaxVatRateIntervalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxEngine;
using MediatR;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Handles <see cref="DeleteTaxVatRateIntervalCommand"/>; the shared reference rows are read-only.</summary>
/// <param name="intervals">The rate intervals.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteTaxVatRateIntervalCommandHandler(IRepository<TaxEngineVatRateInterval> intervals, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteTaxVatRateIntervalCommand>
{
    /// <inheritdoc/>
    public Task Handle(DeleteTaxVatRateIntervalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task HandleCoreAsync(DeleteTaxVatRateIntervalCommand request, CancellationToken cancellationToken)
    {
        var interval = await intervals.GetByIdAsync(request.IntervalId, cancellationToken).ConfigureAwait(false) is { IsDeleted: false } found
            ? found
            : throw TaxEngineErrors.IntervalNotFound();
        if (interval.TenantId is null)
        {
            throw TaxEngineErrors.GlobalReferenceReadOnly();
        }

        intervals.Remove(interval);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
