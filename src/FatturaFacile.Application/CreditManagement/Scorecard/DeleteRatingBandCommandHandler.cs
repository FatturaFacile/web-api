// <copyright file="DeleteRatingBandCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Scorecard;

/// <summary>Handles <see cref="DeleteRatingBandCommand"/>.</summary>
/// <param name="bands">The bands.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteRatingBandCommandHandler(IRepository<CreditRatingBand> bands, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteRatingBandCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteRatingBandCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteRatingBandCommand request, CancellationToken cancellationToken)
    {
        var band = await bands.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw CreditManagementErrors.BandNotFound();
        bands.Remove(band);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
