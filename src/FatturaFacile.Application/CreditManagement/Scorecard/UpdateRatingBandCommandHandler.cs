// <copyright file="UpdateRatingBandCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Scorecard;

/// <summary>Handles <see cref="UpdateRatingBandCommand"/>.</summary>
/// <param name="bands">The bands.</param>
/// <param name="catalogue">The band rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateRatingBandCommandHandler(IRepository<CreditRatingBand> bands, RatingBandCatalogue catalogue, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateRatingBandCommand, RatingBandDto>
{
    /// <inheritdoc/>
    public Task<RatingBandDto> Handle(UpdateRatingBandCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RatingBandDto> HandleCoreAsync(UpdateRatingBandCommand request, CancellationToken cancellationToken)
    {
        var band = await bands.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw CreditManagementErrors.BandNotFound();
        RatingBandRules.Apply(band, request);
        await catalogue.EnsureConsistentAsync(band, cancellationToken).ConfigureAwait(false);
        bands.Update(band);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<RatingBandDto>(band);
    }
}
