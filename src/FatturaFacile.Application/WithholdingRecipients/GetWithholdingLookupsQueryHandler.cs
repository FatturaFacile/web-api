// <copyright file="GetWithholdingLookupsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.WithholdingRecipients;
using MediatR;
using Parameters = FatturaFacile.Application.WithholdingRecipients.WithholdingRecipientParameters;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Handles <see cref="GetWithholdingLookupsQuery"/>.</summary>
public sealed class GetWithholdingLookupsQueryHandler : IRequestHandler<GetWithholdingLookupsQuery, WithholdingLookupsDto>
{
    /// <inheritdoc/>
    public Task<WithholdingLookupsDto> Handle(GetWithholdingLookupsQuery request, CancellationToken cancellationToken)
    {
        var regimes = RecipientRegimes.All
            .Select(r => new RecipientRegimeDto(r, RecipientRegimes.Jurisdiction(r), RecipientRegimes.Currency(r), RecipientRegimes.DefaultCuCausal(r)))
            .ToList();
        var parameters = new WithholdingParametersDto(
            Parameters.OccasionalInpsThreshold,
            Parameters.StampThreshold,
            Parameters.StampAmount,
            Parameters.SportsExemptThreshold,
            Parameters.SportsIrpefThreshold,
            Parameters.SwissDeMinimis,
            Domain.WithholdingRecipients.EnasarcoMandates.All.ToDictionary(m => m, Parameters.EnasarcoCeiling, StringComparer.Ordinal));
        return Task.FromResult(new WithholdingLookupsDto(regimes, RecipientCuCausals.All, RecipientActivityTypes.All, Domain.WithholdingRecipients.EnasarcoMandates.All, parameters));
    }
}
