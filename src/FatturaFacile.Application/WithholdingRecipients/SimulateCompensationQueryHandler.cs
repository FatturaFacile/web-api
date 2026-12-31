// <copyright file="SimulateCompensationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.WithholdingRecipients.Calculation;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.WithholdingRecipients;
using MediatR;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Handles <see cref="SimulateCompensationQuery"/>.</summary>
/// <param name="engine">The calculation engine.</param>
/// <param name="profiles">The recipients.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SimulateCompensationQueryHandler(CompensationEngine engine, IRepository<RecipientProfile> profiles, IMapper mapper)
    : IRequestHandler<SimulateCompensationQuery, CompensationSimulationDto>
{
    /// <inheritdoc/>
    public Task<CompensationSimulationDto> Handle(SimulateCompensationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CompensationSimulationDto> HandleCoreAsync(SimulateCompensationQuery request, CancellationToken cancellationToken)
    {
        RecipientProfile? profile = null;
        if (request.RecipientProfileId is { } id)
        {
            profile = await profiles.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
                ?? throw RequestValidationException.ForField("recipient_profile_id", "The selected recipient profile id is invalid.");
        }

        var input = await engine.InputAsync(request.Facts, profile, cancellationToken).ConfigureAwait(false);
        return mapper.Map<CompensationSimulationDto>(CompensationCalculators.Calculate(input));
    }
}
