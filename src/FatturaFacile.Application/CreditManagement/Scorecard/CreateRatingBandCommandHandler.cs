// <copyright file="CreateRatingBandCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Scorecard;

/// <summary>Handles <see cref="CreateRatingBandCommand"/>.</summary>
/// <param name="bands">The bands.</param>
/// <param name="catalogue">The band rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateRatingBandCommandHandler(IRepository<CreditRatingBand> bands, RatingBandCatalogue catalogue, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateRatingBandCommand, RatingBandDto>
{
    /// <inheritdoc/>
    public Task<RatingBandDto> Handle(CreateRatingBandCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RatingBandDto> HandleCoreAsync(CreateRatingBandCommand request, CancellationToken cancellationToken)
    {
        var band = new CreditRatingBand();
        RatingBandRules.Apply(band, request);
        await catalogue.EnsureConsistentAsync(band, cancellationToken).ConfigureAwait(false);
        await bands.AddAsync(band, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<RatingBandDto>(band);
    }
}
